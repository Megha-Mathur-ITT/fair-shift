using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal class SkillPriorityStrategy : IMatchingStrategy
{
    public MatchingStrategyType Type => MatchingStrategyType.SkillPriority;

    public IReadOnlyList<User> Rank(RankingContext context)
    {
        return context.Volunteers
            .OrderByDescending(volunteer => HasRequiredSkill(context.Shift, volunteer))
            .ThenBy(context.HoursOf)
            .ThenBy(volunteer => volunteer.Name)
            .ToList();
    }

    private static bool HasRequiredSkill(Shift shift, User volunteer)
    {
        if (shift.RequiredSkillId is not int requiredSkillId)
        {
            return true;
        }

        return volunteer.UserSkills.Any(userSkill => userSkill.SkillId == requiredSkillId);
    }
}
