using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Users;

public interface IUserAdministrationService
{
    Task<IReadOnlyList<UserSummaryResponse>> GetUsersAsync(AccountStatus? accountStatus = null);
    Task<UserSummaryResponse> UpdatePlatformAdminAsync(int userId, bool isPlatformAdmin);
    Task<UserSummaryResponse> UpdateAccountStatusAsync(int userId, AccountStatus accountStatus);
}
