using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Skills;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/users/me/skills")]
[Authorize]
public class MySkillsController : ControllerBase
{
    private readonly IUserSkillService _userSkillService;

    public MySkillsController(IUserSkillService userSkillService)
    {
        _userSkillService = userSkillService;
    }

    [HttpGet]
    public Task<IReadOnlyList<SkillResponse>> GetMySkills()
    {
        return _userSkillService.GetSkillsAsync(User.GetUserId());
    }

    [HttpPut]
    public Task<IReadOnlyList<SkillResponse>> ReplaceMySkills(UpdateMySkillsRequest request)
    {
        return _userSkillService.ReplaceSkillsAsync(User.GetUserId(), request.SkillIds);
    }
}
