using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Authorization;

public class EventCoordinatorHandler : AuthorizationHandler<EventCoordinatorHandler.Requirement>
{
    public sealed class Requirement : IAuthorizationRequirement;

    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly EventRouteResolver _eventRouteResolver;

    public EventCoordinatorHandler(IEventMemberRepository eventMemberRepository, EventRouteResolver eventRouteResolver)
    {
        _eventMemberRepository = eventMemberRepository;
        _eventRouteResolver = eventRouteResolver;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        Requirement requirement)
    {
        if (!context.User.TryGetUserId(out var userId)
            || await _eventRouteResolver.FindEventIdAsync(context.Resource) is not { } eventId)
        {
            return;
        }

        if (await _eventMemberRepository.HasRoleAsync(eventId, userId, EventRole.Coordinator))
        {
            context.Succeed(requirement);
        }
    }
}
