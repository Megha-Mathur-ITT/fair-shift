using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class AvailabilityRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        var shift = proposal.Shift;
        if (proposal.Volunteer.AvailabilityWindows.Any(window => CoversWholeShift(window, shift)))
        {
            return [];
        }
        return [new RuleFailure(
            RuleCodes.Availability,
            string.Format(ResponseMessages.RuleOutsideAvailability, shift.StartTime, shift.EndTime))];
    }

    private static bool CoversWholeShift(AvailabilityWindow window, Shift shift)
    {
        return shift.StartTime.Date == shift.EndTime.Date
            && window.DayOfWeek == shift.StartTime.DayOfWeek
            && window.StartTime <= TimeOnly.FromDateTime(shift.StartTime)
            && TimeOnly.FromDateTime(shift.EndTime) <= window.EndTime;
    }
}
