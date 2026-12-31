using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryUserSkillRepository : IUserSkillRepository
{
    private readonly InMemorySkillRepository _skillRepository;
    private readonly List<UserSkill> _pendingAdds = [];
    private readonly List<UserSkill> _pendingRemovals = [];

    public InMemoryUserSkillRepository(InMemorySkillRepository skillRepository)
    {
        _skillRepository = skillRepository;
    }

    public List<UserSkill> SavedUserSkills { get; } = [];

    public Task<List<UserSkill>> GetByUserAsync(int userId) =>
        Task.FromResult(SavedUserSkills
            .Where(userSkill => userSkill.UserId == userId)
            .OrderBy(userSkill => userSkill.Skill.Name)
            .ToList());

    public void Add(UserSkill userSkill) => _pendingAdds.Add(userSkill);

    public void Remove(UserSkill userSkill) => _pendingRemovals.Add(userSkill);

    public Task SaveChangesAsync()
    {
        foreach (var userSkill in _pendingAdds)
        {
            userSkill.Skill = _skillRepository.SavedSkills.Single(skill => skill.Id == userSkill.SkillId);
            SavedUserSkills.Add(userSkill);
        }
        SavedUserSkills.RemoveAll(_pendingRemovals.Contains);

        _pendingAdds.Clear();
        _pendingRemovals.Clear();
        return Task.CompletedTask;
    }
}
