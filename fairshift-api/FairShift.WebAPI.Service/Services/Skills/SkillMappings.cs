using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Skills;

internal static class SkillMappings
{
    public static SkillResponse ToResponse(this Skill skill)
    {
        return new SkillResponse(skill.Id, skill.Name, skill.Code, skill.IsActive);
    }

    public static List<SkillResponse> ToResponses(this IEnumerable<Skill> skills)
    {
        return skills.Select(ToResponse).ToList();
    }
}
