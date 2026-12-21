using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Authorization;

public class ActivePlatformAdminHandler : AuthorizationHandler<ActivePlatformAdminRequirement>
{
    private readonly IUserRepository _userRepository;

    public ActivePlatformAdminHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ActivePlatformAdminRequirement requirement)
    {
        if (context.User.TryGetUserId(out var userId) && await _userRepository.IsActivePlatformAdminAsync(userId))
        {
            context.Succeed(requirement);
        }
    }
}
