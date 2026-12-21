using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Skills;

internal class UserSkillService : IUserSkillService
{
    private readonly IUserSkillRepository _userSkillRepository;
    private readonly ISkillRepository _skillRepository;

    public UserSkillService(IUserSkillRepository userSkillRepository, ISkillRepository skillRepository)
    {
        _userSkillRepository = userSkillRepository;
        _skillRepository = skillRepository;
    }

    public async Task<IReadOnlyList<SkillResponse>> GetSkillsAsync(int userId)
    {
        var userSkills = await _userSkillRepository.GetByUserAsync(userId);
        return userSkills.Select(userSkill => userSkill.Skill).ToResponses();
    }

    /// <summary>Retired skills the user already holds are kept; only new skills must be active.</summary>
    public async Task<IReadOnlyList<SkillResponse>> ReplaceSkillsAsync(int userId, IReadOnlyCollection<int> skillIds)
    {
        var requestedIds = skillIds.ToHashSet();
        var currentSkills = await _userSkillRepository.GetByUserAsync(userId);
        var heldIds = currentSkills.Select(userSkill => userSkill.SkillId).ToHashSet();

        foreach (var removedSkill in currentSkills.Where(userSkill => !requestedIds.Contains(userSkill.SkillId)))
        {
            _userSkillRepository.Remove(removedSkill);
        }
        foreach (var addedId in requestedIds.Where(skillId => !heldIds.Contains(skillId)))
        {
            await EnsureSelectableAsync(addedId);
            _userSkillRepository.Add(new UserSkill { UserId = userId, SkillId = addedId });
        }

        await _userSkillRepository.SaveChangesAsync();
        return await GetSkillsAsync(userId);
    }

    private async Task EnsureSelectableAsync(int skillId)
    {
        var skill = await _skillRepository.FindByIdAsync(skillId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.SkillNotFound, skillId));

        if (!skill.IsActive)
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.SkillNotSelectable, skill.Name),
                ErrorCodes.SkillRetired);
        }
    }
}
