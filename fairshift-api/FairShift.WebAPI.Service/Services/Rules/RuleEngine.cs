namespace FairShift.WebAPI.Service.Services.Rules;

internal class RuleEngine : IRuleEngine
{
    private readonly IReadOnlyList<IShiftRule> _rules;

    public RuleEngine(IEnumerable<IShiftRule> rules)
    {
        _rules = rules.ToList();
    }

    public IReadOnlyList<RuleFailure> FindAllFailures(ProposedAssignment proposal)
    {
        return _rules.SelectMany(rule => rule.FindFailures(proposal)).ToList();
    }
}
