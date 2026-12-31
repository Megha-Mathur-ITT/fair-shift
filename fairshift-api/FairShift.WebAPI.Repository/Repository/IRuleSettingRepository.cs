using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IRuleSettingRepository
{
    Task<List<RuleSetting>> GetAllAsync();
    void Add(RuleSetting setting);
    Task SaveChangesAsync();
}
