using System.Security.Claims;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace FairShift.WebAPI.Test.Auth;

public class EventCoordinatorHandlerTests
{
    private const int TechFestId = 1;
    private const int KaranId = 10;
    private const int RahulId = 11;

    private readonly EventCoordinatorHandler _handler = new(new FixedMembershipRepository(
        (TechFestId, KaranId, EventRole.Coordinator),
        (TechFestId, RahulId, EventRole.Volunteer)));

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

    private static AuthorizationHandlerContext AuthorizationContextFor(int userId, int eventId)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(FairShiftClaimTypes.UserId, userId.ToString())], "Test"));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.RouteValues["eventId"] = eventId.ToString();

        return new AuthorizationHandlerContext([new EventCoordinatorRequirement()], user, httpContext);
    }

    private class FixedMembershipRepository : IEventMemberRepository
    {
        private readonly (int EventId, int UserId, EventRole Role)[] _memberships;

        public FixedMembershipRepository(params (int EventId, int UserId, EventRole Role)[] memberships)
        {
            _memberships = memberships;
        }

        public Task<bool> HasRoleAsync(int eventId, int userId, EventRole role) =>
            Task.FromResult(_memberships.Contains((eventId, userId, role)));
    }
}
