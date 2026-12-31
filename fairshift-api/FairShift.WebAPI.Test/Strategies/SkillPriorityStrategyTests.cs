using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Strategies;

namespace FairShift.WebAPI.Test.Strategies;

public class SkillPriorityStrategyTests
{
    private const int FirstAidSkillId = 1;
    private const int RegistrationSkillId = 2;

    [Fact]
    public void S27_VolunteersWithTheRequiredSkill_AreRankedBeforeFewerHoursWithoutIt()
    {
        var priya = Volunteer(13, "Priya Nair", FirstAidSkillId);
        var rahul = Volunteer(11, "Rahul Sharma", RegistrationSkillId);
        var hours = new Dictionary<int, double> { [priya.Id] = 8, [rahul.Id] = 0 };

        var ranked = new SkillPriorityStrategy().Rank(
            new RankingContext(FirstAidShift(), [priya, rahul], hours));

        Assert.Equal(["Priya Nair", "Rahul Sharma"], ranked.Select(volunteer => volunteer.Name));
    }

    [Fact]
    public void SkilledVolunteersWithFewerHours_AreRankedFirst()
    {
        var priya = Volunteer(13, "Priya Nair", FirstAidSkillId);
        var anu = Volunteer(21, "Anu Shah", FirstAidSkillId);
        var hours = new Dictionary<int, double> { [priya.Id] = 8 };

        var ranked = new SkillPriorityStrategy().Rank(
            new RankingContext(FirstAidShift(), [priya, anu], hours));

        Assert.Equal(["Anu Shah", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    [Fact]
    public void WhenTheShiftNeedsNoSkill_FewerHoursWin()
    {
        var priya = Volunteer(13, "Priya Nair", FirstAidSkillId);
        var anu = Volunteer(21, "Anu Shah", RegistrationSkillId);
        var hours = new Dictionary<int, double> { [priya.Id] = 4 };
        var openShift = new Shift { Id = 1, Title = "Welcome Desk" };

        var ranked = new SkillPriorityStrategy().Rank(new RankingContext(openShift, [priya, anu], hours));

        Assert.Equal(["Anu Shah", "Priya Nair"], ranked.Select(volunteer => volunteer.Name));
    }

    private static User Volunteer(int id, string name, int skillId)
    {
        var volunteer = new User { Id = id, Name = name };
        volunteer.UserSkills.Add(new UserSkill { UserId = id, SkillId = skillId });
        return volunteer;
    }

    private static Shift FirstAidShift() =>
        new() { Id = 1, Title = "First-aid Desk", RequiredSkillId = FirstAidSkillId };
}
