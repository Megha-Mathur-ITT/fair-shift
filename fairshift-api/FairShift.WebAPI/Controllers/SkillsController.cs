using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Skills;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/skills")]
[Authorize]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _skillService;
    private readonly IAuthorizationService _authorizationService;

    public SkillsController(ISkillService skillService, IAuthorizationService authorizationService)
    {
        _skillService = skillService;
        _authorizationService = authorizationService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SkillResponse>>> GetSkills([FromQuery] bool includeInactive = false)
    {
        if (!includeInactive)
        {
            return Ok(await _skillService.GetActiveSkillsAsync());
        }

        var adminCheck = await _authorizationService.AuthorizeAsync(User, AuthorizationPolicies.PlatformAdmin);
        return adminCheck.Succeeded ? Ok(await _skillService.GetAllSkillsAsync()) : Forbid();
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public async Task<ActionResult<SkillResponse>> CreateSkill(CreateSkillRequest request)
    {
        var skill = await _skillService.CreateSkillAsync(request);
        return StatusCode(StatusCodes.Status201Created, skill);
    }

    [HttpPut("{skillId:int}")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<SkillResponse> UpdateSkill(int skillId, UpdateSkillRequest request)
    {
        return _skillService.UpdateSkillAsync(skillId, request);
    }
}
