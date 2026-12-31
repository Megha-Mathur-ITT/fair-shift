using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IUserSkillRepository
{
    Task<List<UserSkill>> GetByUserAsync(int userId);
    void Add(UserSkill userSkill);
    void Remove(UserSkill userSkill);
    Task SaveChangesAsync();
}
