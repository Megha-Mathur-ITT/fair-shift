using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Test.Fakes;

internal static class AssignmentRules
{
    public static RuleEngine CreateEngine() => new([
        new NoOverlapRule(),
        new MaxHoursPerDayRule(),
        new MinRestGapRule(),
        new RequiredSkillRule(),
        new ShiftCapacityRule(),
        new AvailabilityRule()
    ]);
}
