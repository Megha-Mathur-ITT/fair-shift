using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class RequiredSkillRule : IShiftRule
{
    public IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal)
    {
        if (proposal.Shift.RequiredSkill is not { } requiredSkill
            || proposal.Volunteer.UserSkills.Any(userSkill => userSkill.SkillId == requiredSkill.Id))
        {
            return [];
        }
        return [new RuleFailure(
            RuleCodes.RequiredSkill,
            string.Format(ResponseMessages.RuleMissingSkill, requiredSkill.Name))];
    }
}
