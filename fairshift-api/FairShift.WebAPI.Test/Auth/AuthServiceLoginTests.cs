using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Auth;

public class AuthServiceLoginTests
{
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly AuthService _authService;

    public AuthServiceLoginTests()
    {
        _userRepository.SavedUsers.AddRange([DemoUsers.Karan(), DemoUsers.Rahul(), DemoUsers.Inactive()]);
        _authService = new AuthService(
            _userRepository,
            new PlainTextPasswordHasher(),
            new StubAccessTokenGenerator(),
            new FixedTimeProvider());
    }

    [Fact]
    public async Task S04_CorrectCredentials_ReturnsTokenWithCoordinatorMembership()
    {
        var response = await _authService.LoginAsync(NewRequest("karan@fairshift.demo", DemoUsers.Password));

        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.False(response.IsPlatformAdmin);
        var membership = Assert.Single(response.EventMemberships);
        Assert.Equal(EventRole.Coordinator, membership.Role);
        Assert.Equal("Tech Fest 2027", membership.EventTitle);
    }

    [Fact]
    public async Task S04_CorrectCredentials_RecordsLastLoginTime()
    {
        await _authService.LoginAsync(NewRequest("KARAN@fairshift.demo", DemoUsers.Password));

        var karan = _userRepository.SavedUsers.Single(user => user.Email == "karan@fairshift.demo");
        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime, karan.LastLoginAt);
    }

    [Fact]
    public async Task S05_WrongPassword_FailsWithGenericError()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _authService.LoginAsync(NewRequest("rahul@fairshift.demo", "WrongPassword1")));
    }

    [Fact]
    public async Task S05_UnknownEmail_FailsWithSameGenericError()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _authService.LoginAsync(NewRequest("nobody@fairshift.demo", DemoUsers.Password)));
    }

    [Fact]
    public async Task S50_InactiveUser_IsRejectedWithReactivationHint()
    {
        var exception = await Assert.ThrowsAsync<AccountInactiveException>(
            () => _authService.LoginAsync(NewRequest("inactive@fairshift.demo", DemoUsers.Password)));

        Assert.Equal(ErrorCodes.AccountInactive, exception.ErrorCode);
        Assert.Equal(0, _userRepository.SaveCount);
    }

    [Fact]
    public async Task S50_InactiveUserWithWrongPassword_GetsGenericErrorNotStatus()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _authService.LoginAsync(NewRequest("inactive@fairshift.demo", "WrongPassword1")));
    }

    private static LoginRequest NewRequest(string email, string password) => new()
    {
        Email = email,
        Password = password
    };
}
