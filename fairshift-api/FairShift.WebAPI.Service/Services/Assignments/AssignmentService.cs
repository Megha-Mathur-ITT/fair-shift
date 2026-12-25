using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Service.Services.Shifts;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentService : IAssignmentService
{
    private readonly IChangeableShiftFinder _changeableShiftFinder;
    private readonly IAssignmentEligibilityChecker _eligibilityChecker;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IRuleSettingsService _ruleSettingsService;
    private readonly IAssignmentNotifier _assignmentNotifier;
    private readonly IAuditTrail _auditTrail;
    private readonly TimeProvider _timeProvider;

    public AssignmentService(
        IChangeableShiftFinder changeableShiftFinder,
        IAssignmentEligibilityChecker eligibilityChecker,
        IAssignmentRepository assignmentRepository,
        IRuleSettingsService ruleSettingsService,
        IAssignmentNotifier assignmentNotifier,
        IAuditTrail auditTrail,
        TimeProvider timeProvider)
    {
        _changeableShiftFinder = changeableShiftFinder;
        _eligibilityChecker = eligibilityChecker;
        _assignmentRepository = assignmentRepository;
        _ruleSettingsService = ruleSettingsService;
        _assignmentNotifier = assignmentNotifier;
        _auditTrail = auditTrail;
        _timeProvider = timeProvider;
    }

    public async Task<AssignmentResponse> AssignAsync(int shiftId, int volunteerId, int coordinatorUserId)
    {
        var shift = await GetShiftOpenForVolunteerChangesAsync(shiftId);
        var volunteer = await _eligibilityChecker.EnsureCanTakeAsync(shift, volunteerId);

        var assignment = NewAssignment(shift, volunteer, AssignmentStatus.Pending);
        assignment.AssignedByUserId = coordinatorUserId;
        assignment.ResponseDeadline = await ResponseDeadlineFromAsync(assignment.CreatedAt);
        await SaveNewAsync(assignment);

        await _assignmentNotifier.NotifyAssignedAsync(assignment);
        await RecordAuditAsync(coordinatorUserId, AuditActions.AssignmentCreated, assignment);
        return assignment.ToResponse();
    }

    public async Task<AssignmentResponse> ApplyAsync(int shiftId, int volunteerId)
    {
        var shift = await GetShiftOpenForVolunteerChangesAsync(shiftId);
        var volunteer = await _eligibilityChecker.EnsureCanTakeAsync(shift, volunteerId);

        var assignment = NewAssignment(shift, volunteer, AssignmentStatus.Confirmed);
        await SaveNewAsync(assignment);

        await RecordAuditAsync(volunteerId, AuditActions.ShiftApplied, assignment);
        return assignment.ToResponse();
    }

    public async Task RemoveAsync(int shiftId, int volunteerId, int coordinatorUserId)
    {
        var shift = await GetShiftOpenForVolunteerChangesAsync(shiftId);
        var assignment = shift.Assignments.FirstOrDefault(assignment =>
                assignment.VolunteerId == volunteerId && assignment.Status.HoldsSlot())
            ?? throw new NotFoundException(string.Format(ResponseMessages.AssignmentNotFound, volunteerId, shift.Title));

        assignment.Status = AssignmentStatus.Removed;
        assignment.UpdatedAt = UtcNow();
        await _assignmentRepository.SaveChangesAsync();

        await _assignmentNotifier.NotifyRemovedAsync(assignment);
        await RecordAuditAsync(coordinatorUserId, AuditActions.AssignmentRemoved, assignment);
    }

    private async Task<Shift> GetShiftOpenForVolunteerChangesAsync(int shiftId)
    {
        var shift = await _changeableShiftFinder.GetChangeableAsync(shiftId);
        if (shift.HasStartedBy(_timeProvider.GetLocalNow().DateTime))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.ShiftStartedVolunteersLocked, shift.Title),
                ErrorCodes.ShiftAlreadyStarted);
        }
        return shift;
    }

    private Assignment NewAssignment(Shift shift, User volunteer, AssignmentStatus status)
    {
        return new Assignment
        {
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = status,
            CreatedAt = UtcNow()
        };
    }

    private async Task<DateTime> ResponseDeadlineFromAsync(DateTime assignedAt)
    {
        var ruleSettings = await _ruleSettingsService.GetRuleSettingsAsync();
        return assignedAt.AddHours(ruleSettings.AcceptWithinHours);
    }

    private async Task SaveNewAsync(Assignment assignment)
    {
        _assignmentRepository.Add(assignment);
        await _assignmentRepository.SaveChangesAsync();
    }

    private Task RecordAuditAsync(int actorUserId, string action, Assignment assignment)
    {
        var details = new { assignment.ShiftId, assignment.VolunteerId, Status = assignment.Status.ToString() };
        return _auditTrail.RecordAsync(new AuditEntry(actorUserId, action, nameof(Assignment), assignment.Id, details));
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
