using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal class FairnessBalancedStrategy : IMatchingStrategy
{
    public MatchingStrategyType Type => MatchingStrategyType.FairnessBalanced;

    public IReadOnlyList<User> Rank(RankingContext context)
    {
        var poolAverageHours = AveragePoolHours(context);
        return context.Volunteers
            .OrderByDescending(volunteer => poolAverageHours - context.HoursOf(volunteer))
            .ThenBy(volunteer => volunteer.Name)
            .ToList();
    }

    private static double AveragePoolHours(RankingContext context)
    {
        if (context.HoursInEventByVolunteerId.Count == 0)
        {
            return 0;
        }

        return context.HoursInEventByVolunteerId.Values.Average();
    }
}
