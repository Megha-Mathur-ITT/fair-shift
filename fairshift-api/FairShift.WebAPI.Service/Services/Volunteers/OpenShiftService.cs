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
    private readonly TimeProvider _timeProvider;

    public OpenShiftService(
        IShiftRepository shiftRepository,
        IEventLifecycle eventLifecycle,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine,
        TimeProvider timeProvider)
    {
        _shiftRepository = shiftRepository;
        _eventLifecycle = eventLifecycle;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<OpenShiftResponse>> GetOpenShiftsAsync(int volunteerId)
    {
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
            .Where(shift => _eventLifecycle.AcceptsChanges(shift.Event) && !IsHeldBy(shift, volunteerId))
            .ToList();
    }

    private static bool IsHeldBy(Shift shift, int volunteerId)
    {
        return shift.Assignments.Any(assignment =>
            assignment.VolunteerId == volunteerId && assignment.Status.HoldsSlot());
    }

    private static OpenShiftResponse ToResponse(Shift shift)
    {
        var placesTaken = shift.Assignments.Count(assignment => assignment.Status.HoldsSlot());
        return new OpenShiftResponse(
            shift.Id,
            shift.EventId,
            shift.Event.Title,
            shift.Title,
            shift.StartTime,
            shift.EndTime,
            shift.RequiredSkill?.Name,
            shift.Headcount,
            shift.Headcount - placesTaken);
    }
}
