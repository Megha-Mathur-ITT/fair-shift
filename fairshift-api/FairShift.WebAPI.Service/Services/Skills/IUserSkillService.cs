using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Skills;

public interface IUserSkillService
{
    Task<IReadOnlyList<SkillResponse>> GetSkillsAsync(int userId);
    Task<IReadOnlyList<SkillResponse>> ReplaceSkillsAsync(int userId, IReadOnlyCollection<int> skillIds);
}
