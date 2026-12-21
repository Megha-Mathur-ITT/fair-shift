using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Users;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class UserAdministrationServiceTests
{
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly UserAdministrationService _userAdministrationService;
    private readonly AuthService _authService;
    private readonly User _anita = DemoUsers.Anita();
    private readonly User _karan = DemoUsers.Karan();
    private readonly User _rahul = DemoUsers.Rahul();
    private readonly User _inactive = DemoUsers.Inactive();

    public UserAdministrationServiceTests()
    {
        _userRepository.SavedUsers.AddRange([_anita, _karan, _rahul, _inactive]);
        var timeProvider = new FixedTimeProvider();
        _userAdministrationService = new UserAdministrationService(_userRepository, timeProvider);
        _authService = new AuthService(
            _userRepository,
            new PlainTextPasswordHasher(),
            new StubAccessTokenGenerator(),
            timeProvider);
    }

    [Fact]
    public async Task S08_DeactivatedUser_CanNoLongerLogIn()
    {
        var response = await _userAdministrationService.UpdateAccountStatusAsync(_rahul.Id, AccountStatus.Inactive);

        Assert.Equal(AccountStatus.Inactive, response.AccountStatus);
        await Assert.ThrowsAsync<AccountInactiveException>(() => _authService.LoginAsync(LoginAs(_rahul)));
    }

    [Fact]
    public async Task S09_AdminSetsInactiveUserActive_UserCanLogInAgain()
    {
        await _userAdministrationService.UpdateAccountStatusAsync(_inactive.Id, AccountStatus.Active);

        var login = await _authService.LoginAsync(LoginAs(_inactive));

        Assert.Equal(_inactive.Id, login.UserId);
    }

    [Fact]
    public async Task S12_DemotingTheOnlyActiveAdmin_IsBlockedWithExplanation()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _userAdministrationService.UpdatePlatformAdminAsync(_anita.Id, isPlatformAdmin: false));

        Assert.Equal(ErrorCodes.LastActiveAdmin, exception.ErrorCode);
        Assert.True(_anita.IsPlatformAdmin);
        Assert.Equal(0, _userRepository.SaveCount);
    }

    [Fact]
    public async Task S12_DeactivatingTheOnlyActiveAdmin_IsBlocked()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _userAdministrationService.UpdateAccountStatusAsync(_anita.Id, AccountStatus.Inactive));

        Assert.Equal(ErrorCodes.LastActiveAdmin, exception.ErrorCode);
        Assert.Equal(AccountStatus.Active, _anita.AccountStatus);
    }

    [Fact]
    public async Task S12_InactiveAdminDoesNotCountAsTheRemainingAdmin()
    {
        _inactive.IsPlatformAdmin = true;

        await Assert.ThrowsAsync<ConflictException>(
            () => _userAdministrationService.UpdatePlatformAdminAsync(_anita.Id, isPlatformAdmin: false));
    }

    [Fact]
    public async Task S12_DemotingAnAdmin_IsAllowedWhenAnotherActiveAdminExists()
    {
        await _userAdministrationService.UpdatePlatformAdminAsync(_karan.Id, isPlatformAdmin: true);

        var response = await _userAdministrationService.UpdatePlatformAdminAsync(_anita.Id, isPlatformAdmin: false);

        Assert.False(response.IsPlatformAdmin);
        Assert.True(_karan.IsPlatformAdmin);
    }

    [Fact]
    public async Task S52_NeverLoggedInUser_CanBeDeactivatedAndFoundByInactiveFilter()
    {
        Assert.Null(_rahul.LastLoginAt);

        await _userAdministrationService.UpdateAccountStatusAsync(_rahul.Id, AccountStatus.Inactive);
        var inactiveUsers = await _userAdministrationService.GetUsersAsync(AccountStatus.Inactive);

        Assert.Equal(["Inactive User", "Rahul Sharma"], inactiveUsers.Select(user => user.Name));
        await Assert.ThrowsAsync<AccountInactiveException>(() => _authService.LoginAsync(LoginAs(_rahul)));
    }

    [Fact]
    public async Task UnknownUser_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _userAdministrationService.UpdateAccountStatusAsync(999, AccountStatus.Inactive));
    }

    private static LoginRequest LoginAs(User user) => new() { Email = user.Email, Password = DemoUsers.Password };
}
