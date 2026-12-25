namespace FairShift.WebAPI.Service.Services.Rules;

internal interface IRuleEngine
{
    IReadOnlyList<RuleFailure> FindAllFailures(ProposedAssignment proposal);
}
