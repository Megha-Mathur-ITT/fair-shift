using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Strategies;

namespace FairShift.WebAPI.Test.Strategies;

public class MatchingStrategyFactoryTests
{
    private readonly MatchingStrategyFactory _factory = new(
    [
        new LeastLoadedStrategy(),
        new SkillPriorityStrategy(),
        new FairnessBalancedStrategy()
    ]);

    [Theory]
    [InlineData(MatchingStrategyType.LeastLoaded)]
    [InlineData(MatchingStrategyType.SkillPriority)]
    [InlineData(MatchingStrategyType.FairnessBalanced)]
    public void Create_ReturnsTheStrategyStoredOnTheEvent(MatchingStrategyType type)
    {
        var strategy = _factory.Create(type);

        Assert.Equal(type, strategy.Type);
    }
}
