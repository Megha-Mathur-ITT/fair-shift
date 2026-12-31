using System.Globalization;
using FairShift.WebAPI.Repository.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.RuleSettings;

internal class RuleSettingsService : IRuleSettingsService
{
    private readonly IRuleSettingRepository _ruleSettingRepository;
    private readonly TimeProvider _timeProvider;

    public RuleSettingsService(IRuleSettingRepository ruleSettingRepository, TimeProvider timeProvider)
    {
        _ruleSettingRepository = ruleSettingRepository;
        _timeProvider = timeProvider;
    }

    public async Task<RuleSettingsResponse> GetRuleSettingsAsync()
    {
        var storedValueByKey = (await _ruleSettingRepository.GetAllAsync())
            .ToDictionary(setting => setting.Key, setting => int.Parse(setting.Value, CultureInfo.InvariantCulture));

        int ValueOf(string key) => storedValueByKey.GetValueOrDefault(key, RuleSettingDefaults.ValueByKey[key]);

        return new RuleSettingsResponse(
            ValueOf(RuleSettingKeys.MaxHoursPerDay),
            ValueOf(RuleSettingKeys.MinRestGapMinutes),
            ValueOf(RuleSettingKeys.ReminderLeadHours),
            ValueOf(RuleSettingKeys.AcceptWithinHours));
    }

    public async Task<RuleSettingsResponse> UpdateRuleSettingsAsync(UpdateRuleSettingsRequest request, int adminUserId)
    {
        var newSettings = ToResponse(request);
        var storedSettingByKey = (await _ruleSettingRepository.GetAllAsync()).ToDictionary(setting => setting.Key);
        var updatedAt = _timeProvider.GetUtcNow().UtcDateTime;

        foreach (var (key, value) in ToValueByKey(newSettings))
        {
            var setting = storedSettingByKey.GetValueOrDefault(key) ?? AddSetting(key);
            setting.Value = value.ToString(CultureInfo.InvariantCulture);
            setting.UpdatedAt = updatedAt;
            setting.UpdatedByUserId = adminUserId;
        }

        await _ruleSettingRepository.SaveChangesAsync();
        return newSettings;
    }

    private RuleSetting AddSetting(string key)
    {
        var setting = new RuleSetting { Key = key };
        _ruleSettingRepository.Add(setting);
        return setting;
    }

    private static RuleSettingsResponse ToResponse(UpdateRuleSettingsRequest request)
    {
        return new RuleSettingsResponse(
            request.MaxHoursPerDay!.Value,
            request.MinRestGapMinutes!.Value,
            request.ReminderLeadHours!.Value,
            request.AcceptWithinHours!.Value);
    }

    private static Dictionary<string, int> ToValueByKey(RuleSettingsResponse settings)
    {
        return new Dictionary<string, int>
        {
            [RuleSettingKeys.MaxHoursPerDay] = settings.MaxHoursPerDay,
            [RuleSettingKeys.MinRestGapMinutes] = settings.MinRestGapMinutes,
            [RuleSettingKeys.ReminderLeadHours] = settings.ReminderLeadHours,
            [RuleSettingKeys.AcceptWithinHours] = settings.AcceptWithinHours
        };
    }
}
