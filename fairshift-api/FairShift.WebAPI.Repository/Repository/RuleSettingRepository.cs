using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class RuleSettingRepository : IRuleSettingRepository
{
    private readonly FairShiftDbContext _dbContext;

    public RuleSettingRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<RuleSetting>> GetAllAsync()
    {
        return _dbContext.RuleSettings.ToListAsync();
    }

    public void Add(RuleSetting setting)
    {
        _dbContext.RuleSettings.Add(setting);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
