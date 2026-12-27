using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.RuleSettings;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class PendingAssignmentWriter : IPendingAssignmentWriter
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IRuleSettingsService _ruleSettingsService;
    private readonly IAssignmentNotifier _assignmentNotifier;
    private readonly IAuditTrail _auditTrail;
    private readonly TimeProvider _timeProvider;

    public PendingAssignmentWriter(
        IAssignmentRepository assignmentRepository,
        IRuleSettingsService ruleSettingsService,
        IAssignmentNotifier assignmentNotifier,
        IAuditTrail auditTrail,
        TimeProvider timeProvider)
    {
        _assignmentRepository = assignmentRepository;
        _ruleSettingsService = ruleSettingsService;
        _assignmentNotifier = assignmentNotifier;
        _auditTrail = auditTrail;
        _timeProvider = timeProvider;
    }

    public async Task<Assignment> SavePendingAsync(Shift shift, User volunteer, int coordinatorUserId)
    {
        var assignment = NewPending(shift, volunteer, coordinatorUserId);
        assignment.ResponseDeadline = await ResponseDeadlineFromAsync(assignment.CreatedAt);
        _assignmentRepository.Add(assignment);
        await _assignmentRepository.SaveChangesAsync();

        await _assignmentNotifier.NotifyAssignedAsync(assignment);
        await RecordAuditAsync(coordinatorUserId, assignment);
        return assignment;
    }

    private Assignment NewPending(Shift shift, User volunteer, int coordinatorUserId)
    {
        return new Assignment
        {
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = AssignmentStatus.Pending,
            AssignedByUserId = coordinatorUserId,
            CreatedAt = UtcNow()
        };
    }

    private async Task<DateTime> ResponseDeadlineFromAsync(DateTime assignedAt)
    {
        var ruleSettings = await _ruleSettingsService.GetRuleSettingsAsync();
        return assignedAt.AddHours(ruleSettings.AcceptWithinHours);
    }

    private Task RecordAuditAsync(int actorUserId, Assignment assignment)
    {
        var details = new { assignment.ShiftId, assignment.VolunteerId, Status = assignment.Status.ToString() };
        return _auditTrail.RecordAsync(
            new AuditEntry(actorUserId, AuditActions.AssignmentCreated, nameof(Assignment), assignment.Id, details));
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
