using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class MaxHoursPerDayRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        var shift = proposal.Shift;
        var hoursAlreadyAssigned = proposal.OtherHeldShifts
            .Where(heldShift => heldShift.StartDay() == shift.StartDay())
            .Sum(heldShift => heldShift.Duration().TotalHours);
        var totalHours = hoursAlreadyAssigned + shift.Duration().TotalHours;
        var maxHours = proposal.Settings.MaxHoursPerDay;

        if (totalHours <= maxHours)
        {
            return [];
        }
        return [new RuleFailure(
            RuleCodes.MaxHoursPerDay,
            string.Format(ResponseMessages.RuleMaxHoursPerDay, totalHours, shift.StartDay(), hoursAlreadyAssigned, maxHours))];
    }
}
