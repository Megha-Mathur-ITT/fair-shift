using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Volunteers;

internal class OpenShiftService : IOpenShiftService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IProposedAssignmentBuilder _proposedAssignmentBuilder;
    private readonly IRuleEngine _ruleEngine;
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly TimeProvider _timeProvider;

    public OpenShiftService(
        IShiftRepository shiftRepository,
        IEventLifecycle eventLifecycle,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine,
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        TimeProvider timeProvider)
    {
        _shiftRepository = shiftRepository;
        _eventLifecycle = eventLifecycle;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<OpenShiftResponse>> GetOpenShiftsAsync(int volunteerId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var candidateShifts = await FindCandidateShiftsAsync(volunteerId);
        if (candidateShifts.Count == 0)
        {
            return [];
        }

        var proposals = await _proposedAssignmentBuilder.BuildForVolunteerAsync(volunteerId, candidateShifts);
        return proposals
            .Where(proposal => _ruleEngine.FindAllFailures(proposal).Count == 0)
            .Select(proposal => ToResponse(proposal.Shift))
            .ToList();
    }

    private async Task<List<Shift>> FindCandidateShiftsAsync(int volunteerId)
    {
        var now = _timeProvider.GetLocalNow().DateTime;
        var shifts = await _shiftRepository.GetUpcomingInVolunteeredEventsAsync(volunteerId, now);
        await _eventLifecycle.RefreshStatusesAsync(shifts.Select(shift => shift.Event).Distinct().ToList());

        return shifts
            .Where(shift => _eventLifecycle.AcceptsChanges(shift.Event) && !shift.IsHeldBy(volunteerId))
            .ToList();
    }

    private static OpenShiftResponse ToResponse(Shift shift)
    {
        return new OpenShiftResponse(
            shift.Id,
            shift.EventId,
            shift.Event.Title,
            shift.Title,
            shift.StartTime,
            shift.EndTime,
            shift.RequiredSkill?.Name,
            shift.Headcount,
            shift.Headcount - shift.PlacesTaken());
    }
}
