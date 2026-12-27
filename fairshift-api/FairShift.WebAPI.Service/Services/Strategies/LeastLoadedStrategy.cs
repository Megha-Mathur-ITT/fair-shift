using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal class LeastLoadedStrategy : IMatchingStrategy
{
    public MatchingStrategyType Type => MatchingStrategyType.LeastLoaded;

    public IReadOnlyList<User> Rank(RankingContext context)
    {
        return context.Volunteers
            .OrderBy(volunteer => HoursOf(context, volunteer.Id))
            .ThenBy(volunteer => volunteer.Name)
            .ToList();
    }

    private static double HoursOf(RankingContext context, int volunteerId)
    {
        return context.HoursInEventByVolunteerId.GetValueOrDefault(volunteerId);
    }
}
