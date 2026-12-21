using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Skills;

internal class SkillService : ISkillService
{
    private readonly ISkillRepository _skillRepository;
    private readonly TimeProvider _timeProvider;

    public SkillService(ISkillRepository skillRepository, TimeProvider timeProvider)
    {
        _skillRepository = skillRepository;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<SkillResponse>> GetActiveSkillsAsync()
    {
        return (await _skillRepository.GetActiveAsync()).ToResponses();
    }

    public async Task<IReadOnlyList<SkillResponse>> GetAllSkillsAsync()
    {
        return (await _skillRepository.GetAllAsync()).ToResponses();
    }

    public async Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request)
    {
        var name = request.Name.Trim();
        var code = request.Code.Trim().ToUpperInvariant();
        if (await _skillRepository.CodeExistsAsync(code))
        {
            throw CreateDuplicateSkillException(ResponseMessages.SkillCodeAlreadyExists, code);
        }
        if (await _skillRepository.NameExistsAsync(name))
        {
            throw CreateDuplicateSkillException(ResponseMessages.SkillNameAlreadyExists, name);
        }

        var skill = new Skill
        {
            Name = name,
            Code = code,
            IsActive = true,
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        };
        _skillRepository.Add(skill);
        await _skillRepository.SaveChangesAsync();
        return skill.ToResponse();
    }

    public async Task<SkillResponse> UpdateSkillAsync(int skillId, UpdateSkillRequest request)
    {
        var skill = await _skillRepository.FindByIdAsync(skillId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.SkillNotFound, skillId));

        var name = request.Name.Trim();
        if (await _skillRepository.NameExistsForOtherSkillAsync(name, skillId))
        {
            throw CreateDuplicateSkillException(ResponseMessages.SkillNameAlreadyExists, name);
        }

        skill.Name = name;
        skill.IsActive = request.IsActive!.Value;
        await _skillRepository.SaveChangesAsync();
        return skill.ToResponse();
    }

    private static ConflictException CreateDuplicateSkillException(string messageFormat, string value)
    {
        return new ConflictException(string.Format(messageFormat, value), ErrorCodes.SkillAlreadyExists);
    }
}
