using FairShift.WebAPI.Repository.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class RuleSettingsServiceTests
{
    private const int AnitaId = 1;

    private readonly InMemoryRuleSettingRepository _ruleSettingRepository = new();
    private readonly RuleSettingsService _ruleSettingsService;

    public RuleSettingsServiceTests()
    {
        _ruleSettingRepository.SavedSettings.AddRange([
            new RuleSetting { Key = RuleSettingKeys.MaxHoursPerDay, Value = "8" },
            new RuleSetting { Key = RuleSettingKeys.MinRestGapMinutes, Value = "30" },
            new RuleSetting { Key = RuleSettingKeys.ReminderLeadHours, Value = "24" },
            new RuleSetting { Key = RuleSettingKeys.AcceptWithinHours, Value = "24" }
        ]);
        _ruleSettingsService = new RuleSettingsService(_ruleSettingRepository, new FixedTimeProvider());
    }

    [Fact]
    public async Task DemoDefaults_AreReturned()
    {
        var settings = await _ruleSettingsService.GetRuleSettingsAsync();

        Assert.Equal(8, settings.MaxHoursPerDay);
        Assert.Equal(30, settings.MinRestGapMinutes);
        Assert.Equal(24, settings.ReminderLeadHours);
        Assert.Equal(24, settings.AcceptWithinHours);
    }

    [Fact]
    public async Task S13_MaxHoursPerDaySetTo10_IsSavedWithWhoChangedIt()
    {
        await _ruleSettingsService.UpdateRuleSettingsAsync(DefaultsWith(maxHoursPerDay: 10), AnitaId);

        Assert.Equal(10, (await _ruleSettingsService.GetRuleSettingsAsync()).MaxHoursPerDay);
        var stored = StoredSetting(RuleSettingKeys.MaxHoursPerDay);
        Assert.Equal(AnitaId, stored.UpdatedByUserId);
        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime, stored.UpdatedAt);
    }

    [Fact]
    public async Task S14_MinRestGapSetTo45_IsSaved()
    {
        await _ruleSettingsService.UpdateRuleSettingsAsync(DefaultsWith(minRestGapMinutes: 45), AnitaId);

        Assert.Equal(45, (await _ruleSettingsService.GetRuleSettingsAsync()).MinRestGapMinutes);
    }

    [Fact]
    public async Task S53_AcceptWithinHoursChange_IsSaved()
    {
        await _ruleSettingsService.UpdateRuleSettingsAsync(DefaultsWith(acceptWithinHours: 12), AnitaId);

        Assert.Equal(12, (await _ruleSettingsService.GetRuleSettingsAsync()).AcceptWithinHours);
    }

    [Fact]
    public async Task MissingSettingRow_FallsBackToDefaultAndIsCreatedOnSave()
    {
        _ruleSettingRepository.SavedSettings.RemoveAll(setting => setting.Key == RuleSettingKeys.ReminderLeadHours);

        Assert.Equal(24, (await _ruleSettingsService.GetRuleSettingsAsync()).ReminderLeadHours);

        await _ruleSettingsService.UpdateRuleSettingsAsync(DefaultsWith(), AnitaId);
        Assert.Equal("24", StoredSetting(RuleSettingKeys.ReminderLeadHours).Value);
    }

    private RuleSetting StoredSetting(string key) =>
        _ruleSettingRepository.SavedSettings.Single(setting => setting.Key == key);

    private static UpdateRuleSettingsRequest DefaultsWith(
        int maxHoursPerDay = 8,
        int minRestGapMinutes = 30,
        int acceptWithinHours = 24) => new()
    {
        MaxHoursPerDay = maxHoursPerDay,
        MinRestGapMinutes = minRestGapMinutes,
        ReminderLeadHours = 24,
        AcceptWithinHours = acceptWithinHours
    };
}
