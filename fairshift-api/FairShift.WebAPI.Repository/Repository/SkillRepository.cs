using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class SkillRepository : ISkillRepository
{
    private readonly FairShiftDbContext _dbContext;

    public SkillRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Skill>> GetActiveAsync()
    {
        return SkillsOrderedByName().Where(skill => skill.IsActive).ToListAsync();
    }

    public Task<List<Skill>> GetAllAsync()
    {
        return SkillsOrderedByName().ToListAsync();
    }

    public Task<Skill?> FindByIdAsync(int skillId)
    {
        return _dbContext.Skills.FirstOrDefaultAsync(skill => skill.Id == skillId);
    }

    public Task<bool> CodeExistsAsync(string code)
    {
        return _dbContext.Skills.AnyAsync(skill => skill.Code == code);
    }

    public Task<bool> NameExistsAsync(string name)
    {
        return _dbContext.Skills.AnyAsync(skill => skill.Name == name);
    }

    public Task<bool> NameExistsForOtherSkillAsync(string name, int skillId)
    {
        return _dbContext.Skills.AnyAsync(skill => skill.Name == name && skill.Id != skillId);
    }

    public void Add(Skill skill)
    {
        _dbContext.Skills.Add(skill);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<Skill> SkillsOrderedByName()
    {
        return _dbContext.Skills.AsNoTracking().OrderBy(skill => skill.Name);
    }
}
