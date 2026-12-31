using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.Strategies;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AutoAssignService : IAutoAssignService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IMatchingStrategyFactory _matchingStrategyFactory;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IProposedAssignmentBuilder _proposedAssignmentBuilder;
    private readonly IRuleEngine _ruleEngine;
    private readonly IPendingAssignmentWriter _pendingAssignmentWriter;
    private readonly TimeProvider _timeProvider;

    public AutoAssignService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IEventLifecycle eventLifecycle,
        IMatchingStrategyFactory matchingStrategyFactory,
        IShiftRepository shiftRepository,
        IUserRepository userRepository,
        IAssignmentRepository assignmentRepository,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine,
        IPendingAssignmentWriter pendingAssignmentWriter,
        TimeProvider timeProvider)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _eventLifecycle = eventLifecycle;
        _matchingStrategyFactory = matchingStrategyFactory;
        _shiftRepository = shiftRepository;
        _userRepository = userRepository;
        _assignmentRepository = assignmentRepository;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
        _pendingAssignmentWriter = pendingAssignmentWriter;
        _timeProvider = timeProvider;
    }

    public async Task<AutoAssignResponse> AutoAssignAsync(int eventId, int coordinatorUserId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var run = await StartRunAsync(eventId, coordinatorUserId);

        foreach (var shift in await FillableShiftsAsync(eventId))
        {
            await FillShiftAsync(shift, run);
        }

        return run.Tally.ToResponse(await UnfilledShiftsAsync(eventId));
    }

    private async Task<AutoAssignRun> StartRunAsync(int eventId, int coordinatorUserId)
    {
        var @event = await _eventLifecycle.GetChangeableAsync(eventId);
        return new AutoAssignRun(
            await _userRepository.GetActiveVolunteersOfEventAsync(eventId),
            _matchingStrategyFactory.Create(@event.MatchingStrategy),
            coordinatorUserId,
            new AutoAssignTally());
    }

    private async Task FillShiftAsync(Shift shift, AutoAssignRun run)
    {
        var failedVolunteerIds = new HashSet<int>();
        while (shift.PlacesTaken() < shift.Headcount)
        {
            var candidate = await NextCandidateAsync(shift, run, failedVolunteerIds);
            if (candidate is null)
            {
                return;
            }
            await TryAssignAsync(shift, candidate, run, failedVolunteerIds);
        }
    }

    private async Task TryAssignAsync(
        Shift shift,
        User candidate,
        AutoAssignRun run,
        HashSet<int> failedVolunteerIds)
    {
        var reasons = await RuleFailuresAsync(shift, candidate);
        if (reasons.Count > 0)
        {
            failedVolunteerIds.Add(candidate.Id);
            run.Tally.RecordFailure(shift, candidate, reasons);
            return;
        }

        await _pendingAssignmentWriter.SavePendingAsync(shift, candidate, run.CoordinatorUserId);
        run.Tally.RecordAssigned();
    }

    private async Task<User?> NextCandidateAsync(Shift shift, AutoAssignRun run, HashSet<int> failedVolunteerIds)
    {
        var openVolunteers = run.Volunteers
            .Where(volunteer => !shift.IsHeldBy(volunteer.Id) && !failedVolunteerIds.Contains(volunteer.Id))
            .ToList();
        if (openVolunteers.Count == 0)
        {
            return null;
        }

        var hours = await HoursByVolunteerAsync(run.Volunteers, shift.EventId);
        return run.Strategy.Rank(new RankingContext(shift, openVolunteers, hours))[0];
    }

    private async Task<IReadOnlyDictionary<int, double>> HoursByVolunteerAsync(
        IReadOnlyList<User> volunteers,
        int eventId)
    {
        var volunteerIds = volunteers.Select(volunteer => volunteer.Id).ToList();
        var assignments = await _assignmentRepository.GetActiveForVolunteersAsync(volunteerIds);
        return EventHours.ByVolunteer(volunteerIds, assignments, eventId);
    }

    private async Task<IReadOnlyList<string>> RuleFailuresAsync(Shift shift, User volunteer)
    {
        var proposal = (await _proposedAssignmentBuilder.BuildForShiftAsync(shift, [volunteer])).Single();
        return _ruleEngine.FindAllFailures(proposal).Select(failure => failure.Reason).ToList();
    }

    private async Task<List<Shift>> FillableShiftsAsync(int eventId)
    {
        var now = _timeProvider.GetLocalNow().DateTime;
        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        return shifts
            .Where(shift => !shift.IsCancelled && !shift.HasStartedBy(now) && shift.PlacesTaken() < shift.Headcount)
            .ToList();
    }

    private async Task<IReadOnlyList<UnfilledShiftResponse>> UnfilledShiftsAsync(int eventId)
    {
        var shifts = await FillableShiftsAsync(eventId);
        return shifts
            .Select(shift => new UnfilledShiftResponse(shift.Id, shift.Title, shift.Headcount - shift.PlacesTaken()))
            .ToList();
    }

    private sealed record AutoAssignRun(
        IReadOnlyList<User> Volunteers,
        IMatchingStrategy Strategy,
        int CoordinatorUserId,
        AutoAssignTally Tally);
}
