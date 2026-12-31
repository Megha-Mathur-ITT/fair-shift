using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Strategies;

namespace FairShift.WebAPI.Test.Strategies;

public class LeastLoadedStrategyTests
{
    [Fact]
    public void S26_VolunteersWithFewerHours_AreRankedFirst()
    {
        var priya = Volunteer(13, "Priya Nair");
        var anu = Volunteer(21, "Anu Shah");
        var rahul = Volunteer(11, "Rahul Sharma");
        var hours = new Dictionary<int, double> { [priya.Id] = 8, [rahul.Id] = 4 };

        var ranked = new LeastLoadedStrategy().Rank(new RankingContext(Shift(), [priya, anu, rahul], hours));

        Assert.Equal(["Anu Shah", "Rahul Sharma", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    [Fact]
    public void EqualHours_AreBrokenByName()
    {
        var priya = Volunteer(13, "Priya Nair");
        var anu = Volunteer(21, "Anu Shah");

        var ranked = new LeastLoadedStrategy().Rank(new RankingContext(Shift(), [priya, anu], new Dictionary<int, double>()));

        Assert.Equal(["Anu Shah", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    private static User Volunteer(int id, string name) => new() { Id = id, Name = name };

    private static Shift Shift() => new() { Id = 1, Title = "Registration Desk AM" };
}
