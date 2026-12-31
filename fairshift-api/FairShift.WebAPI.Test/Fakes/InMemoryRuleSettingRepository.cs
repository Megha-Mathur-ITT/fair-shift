using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryRuleSettingRepository : IRuleSettingRepository
{
    private readonly List<RuleSetting> _pendingSettings = [];

    public List<RuleSetting> SavedSettings { get; } = [];

    public Task<List<RuleSetting>> GetAllAsync() => Task.FromResult(SavedSettings.ToList());

    public void Add(RuleSetting setting) => _pendingSettings.Add(setting);

    public Task SaveChangesAsync()
    {
        SavedSettings.AddRange(_pendingSettings);
        _pendingSettings.Clear();
        return Task.CompletedTask;
    }
}
