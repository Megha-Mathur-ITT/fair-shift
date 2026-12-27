using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal interface IMatchingStrategy
{
    MatchingStrategyType Type { get; }

    IReadOnlyList<User> Rank(RankingContext context);
}
