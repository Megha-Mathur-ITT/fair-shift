using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class UserSkillRepository : IUserSkillRepository
{
    private readonly FairShiftDbContext _dbContext;

    public UserSkillRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<UserSkill>> GetByUserAsync(int userId)
    {
        return _dbContext.UserSkills
            .Include(userSkill => userSkill.Skill)
            .Where(userSkill => userSkill.UserId == userId)
            .OrderBy(userSkill => userSkill.Skill.Name)
            .ToListAsync();
    }

    public void Add(UserSkill userSkill)
    {
        _dbContext.UserSkills.Add(userSkill);
    }

    public void Remove(UserSkill userSkill)
    {
        _dbContext.UserSkills.Remove(userSkill);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
