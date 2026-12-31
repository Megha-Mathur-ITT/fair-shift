using FairShift.WebAPI.Repository.Constants;

namespace FairShift.WebAPI.Service.Services.RuleSettings;

internal static class RuleSettingDefaults
{
    public static readonly IReadOnlyDictionary<string, int> ValueByKey = new Dictionary<string, int>
    {
        [RuleSettingKeys.MaxHoursPerDay] = 8,
        [RuleSettingKeys.MinRestGapMinutes] = 30,
        [RuleSettingKeys.ReminderLeadHours] = 24,
        [RuleSettingKeys.AcceptWithinHours] = 24
    };
}
