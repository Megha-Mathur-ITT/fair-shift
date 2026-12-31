using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Authorization;

public class EventCreatorHandler : AuthorizationHandler<EventCreatorHandler.Requirement>
{
    public sealed class Requirement : IAuthorizationRequirement;

    private readonly IEventMemberRepository _eventMemberRepository;

    public EventCreatorHandler(IEventMemberRepository eventMemberRepository)
    {
        _eventMemberRepository = eventMemberRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        Requirement requirement)
    {
        if (context.User.TryGetUserId(out var userId)
            && await _eventMemberRepository.HasRoleOnAnyEventAsync(userId, EventRole.Coordinator))
        {
            context.Succeed(requirement);
        }
    }
}
