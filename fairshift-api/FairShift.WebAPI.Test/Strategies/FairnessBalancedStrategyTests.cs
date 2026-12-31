using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Strategies;

namespace FairShift.WebAPI.Test.Strategies;

public class FairnessBalancedStrategyTests
{
    [Fact]
    public void S28_IdleVolunteersBelowThePoolAverage_AreRankedFirst()
    {
        var priya = Volunteer(13, "Priya Nair");
        var anu = Volunteer(21, "Anu Shah");
        var rahul = Volunteer(11, "Rahul Sharma");
        var hours = PoolHours((priya.Id, 8), (rahul.Id, 4), (anu.Id, 0));

        var ranked = new FairnessBalancedStrategy().Rank(
            new RankingContext(Shift(), [priya, anu, rahul], hours));

        Assert.Equal(["Anu Shah", "Rahul Sharma", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    [Fact]
    public void EqualHours_AreBrokenByName()
    {
        var priya = Volunteer(13, "Priya Nair");
        var anu = Volunteer(21, "Anu Shah");
        var hours = PoolHours((priya.Id, 0), (anu.Id, 0));

        var ranked = new FairnessBalancedStrategy().Rank(new RankingContext(Shift(), [priya, anu], hours));

        Assert.Equal(["Anu Shah", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    private static Dictionary<int, double> PoolHours(params (int VolunteerId, double Hours)[] hours)
    {
        return hours.ToDictionary(entry => entry.VolunteerId, entry => entry.Hours);
    }

    private static User Volunteer(int id, string name) => new() { Id = id, Name = name };

    private static Shift Shift() => new() { Id = 1, Title = "Registration Desk AM" };
}
