using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.RuleSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/rule-settings")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public class RuleSettingsController : ControllerBase
{
    private readonly IRuleSettingsService _ruleSettingsService;

    public RuleSettingsController(IRuleSettingsService ruleSettingsService)
    {
        _ruleSettingsService = ruleSettingsService;
    }

    [HttpGet]
    public Task<RuleSettingsResponse> GetRuleSettings()
    {
        return _ruleSettingsService.GetRuleSettingsAsync();
    }

    [HttpPut]
    public Task<RuleSettingsResponse> UpdateRuleSettings(UpdateRuleSettingsRequest request)
    {
        return _ruleSettingsService.UpdateRuleSettingsAsync(request, User.GetUserId());
    }
}
