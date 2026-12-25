using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Service.Services.Assignments;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class ShiftCapacityRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        var shift = proposal.Shift;
        var placesTakenByOthers = shift.Assignments.Count(assignment =>
            assignment.Status.HoldsSlot() && assignment.VolunteerId != proposal.Volunteer.Id);

        if (placesTakenByOthers < shift.Headcount)
        {
            return [];
        }
        return [new RuleFailure(
            RuleCodes.ShiftCapacity,
            string.Format(ResponseMessages.RuleShiftFull, placesTakenByOthers, shift.Headcount))];
    }
}
