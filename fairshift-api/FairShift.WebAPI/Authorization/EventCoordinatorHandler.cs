using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Authorization;

public class EventCoordinatorHandler : AuthorizationHandler<EventCoordinatorRequirement>
{
    private const string EventIdRouteKey = "eventId";

    private readonly IEventMemberRepository _eventMemberRepository;

    public EventCoordinatorHandler(IEventMemberRepository eventMemberRepository)
    {
        _eventMemberRepository = eventMemberRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        EventCoordinatorRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext
            || !int.TryParse(httpContext.GetRouteValue(EventIdRouteKey)?.ToString(), out var eventId)
            || !context.User.TryGetUserId(out var userId))
        {
            return;
        }

        if (await _eventMemberRepository.HasRoleAsync(eventId, userId, EventRole.Coordinator))
        {
            context.Succeed(requirement);
        }
    }
}
