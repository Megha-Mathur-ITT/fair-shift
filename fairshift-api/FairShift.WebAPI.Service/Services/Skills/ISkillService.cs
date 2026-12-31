using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Skills;

public interface ISkillService
{
    Task<IReadOnlyList<SkillResponse>> GetActiveSkillsAsync();
    Task<IReadOnlyList<SkillResponse>> GetAllSkillsAsync();
    Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request);
    Task<SkillResponse> UpdateSkillAsync(int skillId, UpdateSkillRequest request);
}
