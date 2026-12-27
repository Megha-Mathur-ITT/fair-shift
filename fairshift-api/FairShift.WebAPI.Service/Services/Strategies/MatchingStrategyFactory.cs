using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal class MatchingStrategyFactory : IMatchingStrategyFactory
{
    private readonly IReadOnlyDictionary<MatchingStrategyType, IMatchingStrategy> _strategiesByType;

    public MatchingStrategyFactory(IEnumerable<IMatchingStrategy> strategies)
    {
        _strategiesByType = strategies.ToDictionary(strategy => strategy.Type);
    }

    public IMatchingStrategy Create(MatchingStrategyType type)
    {
        if (_strategiesByType.TryGetValue(type, out var strategy))
        {
            return strategy;
        }

        throw new BusinessRuleException(
            string.Format(ResponseMessages.MatchingStrategyNotEnabled, DisplayNameOf(type)),
            ErrorCodes.MatchingStrategyNotEnabled);
    }

    private static string DisplayNameOf(MatchingStrategyType type)
    {
        return type switch
        {
            MatchingStrategyType.SkillPriority => "Skill priority",
            MatchingStrategyType.FairnessBalanced => "Fairness balanced",
            _ => type.ToString()
        };
    }
}
