using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class NoOverlapRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        return proposal.OtherHeldShifts
            .Where(heldShift => proposal.Shift.Overlaps(heldShift))
            .OrderBy(heldShift => heldShift.StartTime)
            .Select(heldShift => new RuleFailure(
                RuleCodes.NoOverlap,
                string.Format(ResponseMessages.RuleOverlap, heldShift.Title, heldShift.EndTime)));
    }
}
