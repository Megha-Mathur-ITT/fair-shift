using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Auth;

public class AuthServiceRegisterTests
{
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly AuthService _authService;

    public AuthServiceRegisterTests()
    {
        _authService = new AuthService(
            _userRepository,
            new PlainTextPasswordHasher(),
            new StubAccessTokenGenerator(),
            new FixedTimeProvider());
    }

    [Fact]
    public async Task S01_ValidRegistration_CreatesActiveMemberWithNoEventRoles()
    {
        var response = await _authService.RegisterAsync(NewRequest("rahul@fairshift.demo"));

        var user = Assert.Single(_userRepository.SavedUsers);
        Assert.Equal(AccountStatus.Active, user.AccountStatus);
        Assert.False(user.IsPlatformAdmin);
        Assert.Empty(user.EventMemberships);
        Assert.False(string.IsNullOrWhiteSpace(response.Message));
    }

    [Fact]
    public async Task S01_ValidRegistration_StoresHashedPasswordAndNormalizedEmail()
    {
        await _authService.RegisterAsync(NewRequest("  Rahul@FairShift.Demo "));

        var user = Assert.Single(_userRepository.SavedUsers);
        Assert.Equal("rahul@fairshift.demo", user.Email);
        Assert.NotEqual("Password123!", user.PasswordHash);
        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime, user.CreatedAt);
    }

    [Fact]
    public async Task S02_EmailAlreadyInUse_IsRejectedWithoutCreatingDuplicate()
    {
        _userRepository.SavedUsers.Add(DemoUsers.Rahul());

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _authService.RegisterAsync(NewRequest("RAHUL@fairshift.demo")));

        Assert.Equal(ErrorCodes.EmailAlreadyRegistered, exception.ErrorCode);
        Assert.Single(_userRepository.SavedUsers);
    }

    private static RegisterRequest NewRequest(string email) => new()
    {
        Name = "Rahul Sharma",
        Email = email,
        Password = "Password123!"
    };
}
