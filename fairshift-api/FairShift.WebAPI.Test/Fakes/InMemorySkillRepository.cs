using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

/// <summary>Compares names and codes case-insensitively, like the SQL Server default collation.</summary>
internal class InMemorySkillRepository : ISkillRepository
{
    private readonly List<Skill> _pendingSkills = [];

    public List<Skill> SavedSkills { get; } = [];

    public Task<List<Skill>> GetActiveAsync() =>
        Task.FromResult(SavedSkills.Where(skill => skill.IsActive).OrderBy(skill => skill.Name).ToList());

    public Task<List<Skill>> GetAllAsync() =>
        Task.FromResult(SavedSkills.OrderBy(skill => skill.Name).ToList());

    public Task<Skill?> FindByIdAsync(int skillId) =>
        Task.FromResult(SavedSkills.FirstOrDefault(skill => skill.Id == skillId));

    public Task<bool> CodeExistsAsync(string code) =>
        Task.FromResult(SavedSkills.Any(skill => SameText(skill.Code, code)));

    public Task<bool> NameExistsAsync(string name) =>
        Task.FromResult(SavedSkills.Any(skill => SameText(skill.Name, name)));

    public Task<bool> NameExistsForOtherSkillAsync(string name, int skillId) =>
        Task.FromResult(SavedSkills.Any(skill => SameText(skill.Name, name) && skill.Id != skillId));

    public void Add(Skill skill) => _pendingSkills.Add(skill);

    public Task SaveChangesAsync()
    {
        foreach (var skill in _pendingSkills)
        {
            skill.Id = SavedSkills.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            SavedSkills.Add(skill);
        }

        _pendingSkills.Clear();
        return Task.CompletedTask;
    }

    private static bool SameText(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}
