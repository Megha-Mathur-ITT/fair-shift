using System.Security.Claims;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Security;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace FairShift.WebAPI.Test.Auth;

public class EventCoordinatorHandlerTests
{
    private const int TechFestId = 1;
    private const int KaranId = 10;
    private const int RahulId = 11;

    private readonly EventCoordinatorHandler _handler;

    public EventCoordinatorHandlerTests()
    {
        var memberRepository = new InMemoryEventMemberRepository();
        memberRepository.SavedMembers.AddRange([
            new EventMember { EventId = TechFestId, UserId = KaranId, Role = EventRole.Coordinator },
            new EventMember { EventId = TechFestId, UserId = RahulId, Role = EventRole.Volunteer }
        ]);
        _handler = new EventCoordinatorHandler(memberRepository);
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

    internal static AuthorizationHandlerContext AuthorizationContextFor(int userId, int eventId)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(FairShiftClaimTypes.UserId, userId.ToString())], "Test"));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.RouteValues["eventId"] = eventId.ToString();

        return new AuthorizationHandlerContext([new EventCoordinatorRequirement()], user, httpContext);
    }
}
