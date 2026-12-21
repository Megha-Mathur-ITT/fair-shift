using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Users;

internal class UserAdministrationService : IUserAdministrationService
{
    private readonly IUserRepository _userRepository;
    private readonly TimeProvider _timeProvider;

    public UserAdministrationService(IUserRepository userRepository, TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<UserSummaryResponse>> GetUsersAsync(AccountStatus? accountStatus = null)
    {
        var users = await _userRepository.GetWithMembershipsAsync(accountStatus);
        return users.Select(user => user.ToSummaryResponse()).ToList();
    }

    public async Task<UserSummaryResponse> UpdatePlatformAdminAsync(int userId, bool isPlatformAdmin)
    {
        var user = await GetUserAsync(userId);
        if (!isPlatformAdmin)
        {
            await EnsureAnotherActiveAdminRemainsAsync(user);
        }

        user.IsPlatformAdmin = isPlatformAdmin;
        return await SaveUserAsync(user);
    }

    public async Task<UserSummaryResponse> UpdateAccountStatusAsync(int userId, AccountStatus accountStatus)
    {
        var user = await GetUserAsync(userId);
        if (accountStatus == AccountStatus.Inactive)
        {
            await EnsureAnotherActiveAdminRemainsAsync(user);
        }

        user.AccountStatus = accountStatus;
        return await SaveUserAsync(user);
    }

    private async Task<User> GetUserAsync(int userId)
    {
        return await _userRepository.FindWithMembershipsByIdAsync(userId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, userId));
    }

    private async Task EnsureAnotherActiveAdminRemainsAsync(User user)
    {
        var isActiveAdmin = user.IsPlatformAdmin && user.AccountStatus == AccountStatus.Active;
        if (isActiveAdmin && await _userRepository.CountActivePlatformAdminsAsync() <= 1)
        {
            throw new ConflictException(ResponseMessages.LastActiveAdmin, ErrorCodes.LastActiveAdmin);
        }
    }

    private async Task<UserSummaryResponse> SaveUserAsync(User user)
    {
        user.UpdatedAt = _timeProvider.GetUtcNow().UtcDateTime;
        await _userRepository.SaveChangesAsync();
        return user.ToSummaryResponse();
    }
}
