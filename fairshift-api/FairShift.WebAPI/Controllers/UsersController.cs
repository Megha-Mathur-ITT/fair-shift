using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public class UsersController : ControllerBase
{
    private readonly IUserAdministrationService _userAdministrationService;

    public UsersController(IUserAdministrationService userAdministrationService)
    {
        _userAdministrationService = userAdministrationService;
    }

    [HttpGet]
    public Task<IReadOnlyList<UserSummaryResponse>> GetUsers([FromQuery] AccountStatus? accountStatus)
    {
        return _userAdministrationService.GetUsersAsync(accountStatus);
    }

    [HttpPut("{userId:int}/platform-admin")]
    public Task<UserSummaryResponse> UpdatePlatformAdmin(int userId, UpdatePlatformAdminRequest request)
    {
        return _userAdministrationService.UpdatePlatformAdminAsync(userId, request.IsPlatformAdmin!.Value);
    }

    [HttpPut("{userId:int}/status")]
    public Task<UserSummaryResponse> UpdateAccountStatus(int userId, UpdateAccountStatusRequest request)
    {
        return _userAdministrationService.UpdateAccountStatusAsync(userId, request.AccountStatus!.Value);
    }
}
