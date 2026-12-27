using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Auth;

public class EventVolunteerHandlerTests
{
    private const int TechFestId = 1;
    private const int TechFestShiftId = 5;
    private const int KaranId = 10;
    private const int RahulId = 11;

    private readonly EventVolunteerHandler _handler;

    public EventVolunteerHandlerTests()
    {
        var memberRepository = new InMemoryEventMemberRepository();
        memberRepository.SavedMembers.AddRange([
            new EventMember { EventId = TechFestId, UserId = KaranId, Role = EventRole.Coordinator },
            new EventMember { EventId = TechFestId, UserId = RahulId, Role = EventRole.Volunteer }
        ]);
        var eventRepository = new InMemoryEventRepository();
        var shiftRepository = new InMemoryShiftRepository(eventRepository);
        shiftRepository.SavedShifts.Add(new Shift { Id = TechFestShiftId, EventId = TechFestId });
        var joinRequestRepository = new InMemoryEventJoinRequestRepository(eventRepository, new InMemoryUserRepository());

        _handler = new EventVolunteerHandler(
            memberRepository,
            new EventRouteResolver(
                shiftRepository, joinRequestRepository, new InMemoryAssignmentRepository(shiftRepository)));
    }

    [Theory]
    [InlineData(RahulId, true)]
    [InlineData(KaranId, false)]
    public async Task S37_OnlyVolunteersOfTheShiftsEvent_MayApply(int userId, bool expectedAllowed)
    {
        var context = AuthorizationContexts.For(
            new EventVolunteerHandler.Requirement(), userId, (RouteParameters.ShiftId, TechFestShiftId));

        await _handler.HandleAsync(context);

        Assert.Equal(expectedAllowed, context.HasSucceeded);
    }
}
