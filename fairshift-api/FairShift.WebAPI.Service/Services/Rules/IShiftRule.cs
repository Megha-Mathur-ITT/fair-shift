namespace FairShift.WebAPI.Service.Services.Rules;

internal interface IShiftRule
{
    IEnumerable<RuleFailure> FindFailures(ProposedAssignment proposal);
}
