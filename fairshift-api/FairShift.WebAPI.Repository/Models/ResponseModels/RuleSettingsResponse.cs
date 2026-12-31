namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record RuleSettingsResponse(
    int MaxHoursPerDay,
    int MinRestGapMinutes,
    int ReminderLeadHours,
    int AcceptWithinHours
);
