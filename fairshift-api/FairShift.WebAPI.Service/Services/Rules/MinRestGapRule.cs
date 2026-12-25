using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class MinRestGapRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        var minimumRest = TimeSpan.FromMinutes(proposal.Settings.MinRestGapMinutes);
        return proposal.OtherHeldShifts
            .Where(heldShift => IsRestTooShort(proposal.Shift.RestBetween(heldShift), minimumRest))
            .OrderBy(heldShift => heldShift.StartTime)
            .Select(heldShift => ToFailure(proposal.Shift, heldShift, minimumRest));
    }

    private static bool IsRestTooShort(TimeSpan rest, TimeSpan minimumRest)
    {
        return rest >= TimeSpan.Zero && rest < minimumRest;
    }

    private static RuleFailure ToFailure(Shift shift, Shift heldShift, TimeSpan minimumRest)
    {
        var rest = shift.RestBetween(heldShift);
        return new RuleFailure(
            RuleCodes.MinRestGap,
            string.Format(
                ResponseMessages.RuleMinRestGap,
                (int)rest.TotalMinutes,
                heldShift.Title,
                (int)minimumRest.TotalMinutes,
                (int)(minimumRest - rest).TotalMinutes));
    }
}
