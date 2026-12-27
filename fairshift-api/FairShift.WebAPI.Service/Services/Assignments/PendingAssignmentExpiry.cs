using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class PendingAssignmentExpiry : IPendingAssignmentExpiry
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IAssignmentNotifier _assignmentNotifier;
    private readonly TimeProvider _timeProvider;

    public PendingAssignmentExpiry(
        IAssignmentRepository assignmentRepository,
        IAssignmentNotifier assignmentNotifier,
        TimeProvider timeProvider)
    {
        _assignmentRepository = assignmentRepository;
        _assignmentNotifier = assignmentNotifier;
        _timeProvider = timeProvider;
    }

    public async Task ExpireOverdueAsync()
    {
        var overdue = await _assignmentRepository.GetOverduePendingAsync(UtcNow());
        if (overdue.Count == 0)
        {
            return;
        }

        foreach (var assignment in overdue)
        {
            MarkExpired(assignment);
        }
        await _assignmentRepository.SaveChangesAsync();

        foreach (var assignment in overdue)
        {
            await _assignmentNotifier.NotifyExpiredAsync(assignment);
        }
    }

    private void MarkExpired(Assignment assignment)
    {
        var now = UtcNow();
        assignment.Status = AssignmentStatus.Expired;
        assignment.UpdatedAt = now;
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
