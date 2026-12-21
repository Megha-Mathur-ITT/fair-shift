using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Auth;

public class EventViewerAndCreatorHandlerTests
{
    private const int TechFestId = 1;
    private const int AnitaId = 1;
    private const int KaranId = 10;
    private const int RahulId = 11;

    private readonly EventViewerHandler _viewerHandler;
    private readonly EventCreatorHandler _creatorHandler;

    public EventViewerAndCreatorHandlerTests()
    {
        var userRepository = new InMemoryUserRepository();
        userRepository.SavedUsers.AddRange([DemoUsers.Anita(), DemoUsers.Karan(), DemoUsers.Rahul()]);
        var memberRepository = new InMemoryEventMemberRepository();
        memberRepository.SavedMembers.AddRange([
            new EventMember { EventId = TechFestId, UserId = KaranId, Role = EventRole.Coordinator },
            new EventMember { EventId = TechFestId, UserId = RahulId, Role = EventRole.Volunteer }
        ]);
        _viewerHandler = new EventViewerHandler(
            userRepository, memberRepository, EventRouteResolvers.ForEventRoutesOnly());
        _creatorHandler = new EventCreatorHandler(memberRepository);
    }

    [Theory]
    [InlineData(AnitaId, true)]
    [InlineData(KaranId, true)]
    [InlineData(RahulId, false)]
    public async Task EventDetails_AreVisibleToAdminAndCoordinatorOnly(int userId, bool expectedAllowed)
    {
        var context = AuthorizationContexts.For(
            new EventViewerHandler.Requirement(), userId, (RouteParameters.EventId, TechFestId));

        await _viewerHandler.HandleAsync(context);

        Assert.Equal(expectedAllowed, context.HasSucceeded);
    }

    [Theory]
    [InlineData(KaranId, true)]
    [InlineData(RahulId, false)]
    [InlineData(AnitaId, false)]
    public async Task S15_OnlyExistingCoordinators_CanCreateEvents(int userId, bool expectedAllowed)
    {
        var context = AuthorizationContexts.For(new EventCreatorHandler.Requirement(), userId);

        await _creatorHandler.HandleAsync(context);

        Assert.Equal(expectedAllowed, context.HasSucceeded);
    }
}
