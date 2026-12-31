using System.Security.Claims;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Security;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.AspNetCore.Authorization;

namespace FairShift.WebAPI.Test.Auth;

public class ActivePlatformAdminHandlerTests
{
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly ActivePlatformAdminHandler _handler;
    private readonly User _anita = DemoUsers.Anita();

    public ActivePlatformAdminHandlerTests()
    {
        _userRepository.SavedUsers.AddRange([_anita, DemoUsers.Rahul()]);
        _handler = new ActivePlatformAdminHandler(_userRepository);
    }

    [Fact]
    public async Task ActiveAdmin_IsAllowed()
    {
        Assert.True(await IsAllowedAsync(_anita.Id));
    }

    [Fact]
    public async Task S06_NonAdmin_IsDenied()
    {
        Assert.False(await IsAllowedAsync(userId: 11));
    }

    [Fact]
    public async Task S12_DemotedAdminWithOldToken_IsDeniedImmediately()
    {
        _anita.IsPlatformAdmin = false;

        Assert.False(await IsAllowedAsync(_anita.Id));
    }

    [Fact]
    public async Task S08_DeactivatedAdminWithOldToken_IsDeniedImmediately()
    {
        _anita.AccountStatus = AccountStatus.Inactive;

        Assert.False(await IsAllowedAsync(_anita.Id));
    }

    private async Task<bool> IsAllowedAsync(int userId)
    {
        var tokenStillClaimingAdmin = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(FairShiftClaimTypes.UserId, userId.ToString()),
                new Claim(FairShiftClaimTypes.IsPlatformAdmin, "true")
            ],
            "Test"));
        var context = new AuthorizationHandlerContext(
            [new ActivePlatformAdminHandler.Requirement()], tokenStillClaimingAdmin, resource: null);

        await _handler.HandleAsync(context);
        return context.HasSucceeded;
    }
}
