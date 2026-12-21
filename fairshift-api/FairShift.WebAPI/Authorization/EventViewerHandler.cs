using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Authorization;

public class EventViewerHandler : AuthorizationHandler<EventViewerHandler.Requirement>
{
    public sealed class Requirement : IAuthorizationRequirement;

    private readonly IUserRepository _userRepository;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly EventRouteResolver _eventRouteResolver;

    public EventViewerHandler(
        IUserRepository userRepository,
        IEventMemberRepository eventMemberRepository,
        EventRouteResolver eventRouteResolver)
    {
        _userRepository = userRepository;
        _eventMemberRepository = eventMemberRepository;
        _eventRouteResolver = eventRouteResolver;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        Requirement requirement)
    {
        if (!context.User.TryGetUserId(out var userId))
        {
            return;
        }

        if (await _userRepository.IsActivePlatformAdminAsync(userId) || await CoordinatesTargetEventAsync(context, userId))
        {
            context.Succeed(requirement);
        }
    }

    private async Task<bool> CoordinatesTargetEventAsync(AuthorizationHandlerContext context, int userId)
    {
        return await _eventRouteResolver.FindEventIdAsync(context.Resource) is { } eventId
            && await _eventMemberRepository.HasRoleAsync(eventId, userId, EventRole.Coordinator);
    }
}
