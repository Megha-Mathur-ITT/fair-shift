using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Test.Auth;

public class EventCoordinatorHandlerTests
{
    private const int TechFestId = 1;
    private const int TechFestShiftId = 5;
    private const int TechFestJoinRequestId = 7;
    private const int CharityDriveId = 2;
    private const int KaranId = 10;
    private const int RahulId = 11;

    private readonly EventCoordinatorHandler _handler;

    public EventCoordinatorHandlerTests()
    {
        var memberRepository = new InMemoryEventMemberRepository();
        memberRepository.SavedMembers.AddRange([
            new EventMember { EventId = TechFestId, UserId = KaranId, Role = EventRole.Coordinator },
            new EventMember { EventId = TechFestId, UserId = RahulId, Role = EventRole.Volunteer },
            new EventMember { EventId = CharityDriveId, UserId = KaranId, Role = EventRole.Volunteer }
        ]);
        var eventRepository = new InMemoryEventRepository();
        var shiftRepository = new InMemoryShiftRepository(eventRepository);
        shiftRepository.SavedShifts.Add(new Shift { Id = TechFestShiftId, EventId = TechFestId });
        var joinRequestRepository = new InMemoryEventJoinRequestRepository(eventRepository, new InMemoryUserRepository());
        joinRequestRepository.SavedRequests.Add(new EventJoinRequest { Id = TechFestJoinRequestId, EventId = TechFestId });

        _handler = new EventCoordinatorHandler(
            memberRepository,
            new EventRouteResolver(
                shiftRepository, joinRequestRepository, new InMemoryAssignmentRepository(shiftRepository)));
    }

    [Fact]
    public async Task S06_VolunteerCallingCoordinatorApi_IsDenied()
    {
        var context = AuthorizationContextFor(RahulId, TechFestId);

        await _handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task S04_CoordinatorOfEvent_IsAllowed()
    {
        var context = AuthorizationContextFor(KaranId, TechFestId);

        await _handler.HandleAsync(context);

        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task CoordinatorOfAnotherEvent_IsDenied()
    {
        var context = AuthorizationContextFor(KaranId, eventId: 99);

        await _handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task S51_CoordinatorOnOneEvent_IsOnlyAVolunteerOnAnother()
    {
        var context = AuthorizationContextFor(KaranId, CharityDriveId);

        await _handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task ShiftRoute_IsAuthorizedAgainstTheShiftsEvent()
    {
        var context = AuthorizationContexts.For(
            new EventCoordinatorHandler.Requirement(), KaranId, (RouteParameters.ShiftId, TechFestShiftId));

        await _handler.HandleAsync(context);

        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task UnknownShift_IsDenied()
    {
        var context = AuthorizationContexts.For(
            new EventCoordinatorHandler.Requirement(), KaranId, (RouteParameters.ShiftId, 999));

        await _handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }

    [Theory]
    [InlineData(KaranId, true)]
    [InlineData(RahulId, false)]
    public async Task O09_JoinRequestRoute_OnlyThatEventsCoordinatorMayReview(int userId, bool expectedAllowed)
    {
        var context = AuthorizationContexts.For(
            new EventCoordinatorHandler.Requirement(), userId, (RouteParameters.JoinRequestId, TechFestJoinRequestId));

        await _handler.HandleAsync(context);

        Assert.Equal(expectedAllowed, context.HasSucceeded);
    }

    internal static AuthorizationHandlerContext AuthorizationContextFor(int userId, int eventId) =>
        AuthorizationContexts.For(
            new EventCoordinatorHandler.Requirement(), userId, (RouteParameters.EventId, eventId));
}
