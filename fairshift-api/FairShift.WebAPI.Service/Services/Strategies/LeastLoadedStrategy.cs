using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal class LeastLoadedStrategy : IMatchingStrategy
{
    public MatchingStrategyType Type => MatchingStrategyType.LeastLoaded;

    public IReadOnlyList<User> Rank(RankingContext context)
    {
        return context.Volunteers
            .OrderBy(context.HoursOf)
            .ThenBy(volunteer => volunteer.Name)
            .ToList();
    }
}
