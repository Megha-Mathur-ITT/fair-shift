using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.RuleSettings;

public interface IRuleSettingsService
{
    Task<RuleSettingsResponse> GetRuleSettingsAsync();
    Task<RuleSettingsResponse> UpdateRuleSettingsAsync(UpdateRuleSettingsRequest request, int adminUserId);
}
