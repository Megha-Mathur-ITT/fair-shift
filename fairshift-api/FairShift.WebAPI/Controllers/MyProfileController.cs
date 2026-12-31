using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/users/me/profile")]
[Authorize]
public class MyProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public MyProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpPut]
    public Task<CurrentUserResponse> UpdateMyProfile(UpdateProfileRequest request)
    {
        return _profileService.UpdateNameAsync(User.GetUserId(), request.Name);
    }
}
