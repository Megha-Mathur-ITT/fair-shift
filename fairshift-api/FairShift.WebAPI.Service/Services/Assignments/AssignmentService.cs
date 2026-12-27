using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.Shifts;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentService : IAssignmentService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IChangeableShiftFinder _changeableShiftFinder;
    private readonly IAssignmentEligibilityChecker _eligibilityChecker;
    private readonly IPendingAssignmentWriter _pendingAssignmentWriter;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IAssignmentNotifier _assignmentNotifier;
    private readonly IAuditTrail _auditTrail;
    private readonly TimeProvider _timeProvider;

    public AssignmentService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IChangeableShiftFinder changeableShiftFinder,
        IAssignmentEligibilityChecker eligibilityChecker,
        IPendingAssignmentWriter pendingAssignmentWriter,
        IAssignmentRepository assignmentRepository,
        IAssignmentNotifier assignmentNotifier,
        IAuditTrail auditTrail,
        TimeProvider timeProvider)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _changeableShiftFinder = changeableShiftFinder;
        _eligibilityChecker = eligibilityChecker;
        _pendingAssignmentWriter = pendingAssignmentWriter;
        _assignmentRepository = assignmentRepository;
        _assignmentNotifier = assignmentNotifier;
        _auditTrail = auditTrail;
        _timeProvider = timeProvider;
    }

    public async Task<AssignmentResponse> AssignAsync(int shiftId, int volunteerId, int coordinatorUserId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var shift = await GetShiftOpenForVolunteerChangesAsync(shiftId);
        var volunteer = await _eligibilityChecker.EnsureCanTakeAsync(shift, volunteerId);
        var assignment = await _pendingAssignmentWriter.SavePendingAsync(shift, volunteer, coordinatorUserId);
        return assignment.ToResponse();
    }

    public async Task<AssignmentResponse> ApplyAsync(int shiftId, int volunteerId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var shift = await GetShiftOpenForVolunteerChangesAsync(shiftId);
        var volunteer = await _eligibilityChecker.EnsureCanTakeAsync(shift, volunteerId);

        var assignment = NewConfirmed(shift, volunteer);
        _assignmentRepository.Add(assignment);
        await _assignmentRepository.SaveChangesAsync();

        await RecordAuditAsync(volunteerId, AuditActions.ShiftApplied, assignment);
        return assignment.ToResponse();
    }

    public async Task RemoveAsync(int shiftId, int volunteerId, int coordinatorUserId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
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

    public async Task<AssignmentResponse> AcceptAsync(int assignmentId, int volunteerId)
    {
        var assignment = await GetOwnPendingAsync(assignmentId, volunteerId);
        await GetShiftOpenForVolunteerChangesAsync(assignment.ShiftId);

        MarkResponded(assignment, AssignmentStatus.Confirmed);
        await _assignmentRepository.SaveChangesAsync();
        await RecordAuditAsync(volunteerId, AuditActions.AssignmentAccepted, assignment);
        return assignment.ToResponse();
    }

    public async Task DeclineAsync(int assignmentId, int volunteerId)
    {
        var assignment = await GetOwnPendingAsync(assignmentId, volunteerId);
        await GetShiftOpenForVolunteerChangesAsync(assignment.ShiftId);

        MarkResponded(assignment, AssignmentStatus.Declined);
        await _assignmentRepository.SaveChangesAsync();

        await _assignmentNotifier.NotifyDeclinedAsync(assignment);
        await RecordAuditAsync(volunteerId, AuditActions.AssignmentDeclined, assignment);
    }

    private async Task<Assignment> GetOwnPendingAsync(int assignmentId, int volunteerId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var assignment = await _assignmentRepository.FindByIdAsync(assignmentId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.AssignmentNotFoundById, assignmentId));

        EnsureOwnedBy(assignment, volunteerId);
        EnsureStillPending(assignment);
        EnsureDeadlineOpen(assignment);
        return assignment;
    }

    private static void EnsureOwnedBy(Assignment assignment, int volunteerId)
    {
        if (assignment.VolunteerId != volunteerId)
        {
            throw new BusinessRuleException(ResponseMessages.AssignmentNotYours, ErrorCodes.AssignmentNotYours);
        }
    }

    private static void EnsureStillPending(Assignment assignment)
    {
        if (assignment.Status != AssignmentStatus.Pending)
        {
            throw new ConflictException(ResponseMessages.AssignmentNotPending, ErrorCodes.AssignmentNotPending);
        }
    }

    private void EnsureDeadlineOpen(Assignment assignment)
    {
        if (assignment.ResponseDeadline is { } deadline && deadline < UtcNow())
        {
            throw new ConflictException(
                string.Format(ResponseMessages.AssignmentDeadlinePassed, assignment.Shift.Title),
                ErrorCodes.AssignmentDeadlinePassed);
        }
    }

    private void MarkResponded(Assignment assignment, AssignmentStatus status)
    {
        var now = UtcNow();
        assignment.Status = status;
        assignment.RespondedAt = now;
        assignment.UpdatedAt = now;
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

    private Assignment NewConfirmed(Shift shift, User volunteer)
    {
        return new Assignment
        {
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = AssignmentStatus.Confirmed,
            CreatedAt = UtcNow()
        };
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
