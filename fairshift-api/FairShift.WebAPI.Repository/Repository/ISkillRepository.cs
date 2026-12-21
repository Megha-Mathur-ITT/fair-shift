using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface ISkillRepository
{
    Task<List<Skill>> GetActiveAsync();
    Task<List<Skill>> GetAllAsync();
    Task<Skill?> FindByIdAsync(int skillId);
    Task<bool> CodeExistsAsync(string code);
    Task<bool> NameExistsAsync(string name);
    Task<bool> NameExistsForOtherSkillAsync(string name, int skillId);
    void Add(Skill skill);
    Task SaveChangesAsync();
}
