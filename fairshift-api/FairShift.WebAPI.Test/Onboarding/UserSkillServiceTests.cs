using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Skills;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Onboarding;

public class UserSkillServiceTests
{
    private const int PriyaId = 13;
    private const int FirstAidId = 1;
    private const int RegistrationId = 2;
    private const int RetiredSkillId = 3;

    private readonly InMemorySkillRepository _skillRepository = new();
    private readonly InMemoryUserSkillRepository _userSkillRepository;
    private readonly UserSkillService _userSkillService;

    public UserSkillServiceTests()
    {
        _skillRepository.SavedSkills.AddRange([
            new Skill { Id = FirstAidId, Name = "First Aid", Code = "FIRST_AID", IsActive = true },
            new Skill { Id = RegistrationId, Name = "Registration", Code = "REGISTRATION", IsActive = true },
            new Skill { Id = RetiredSkillId, Name = "Fax Operator", Code = "FAX", IsActive = false }
        ]);
        _userSkillRepository = new InMemoryUserSkillRepository(_skillRepository);
        _userSkillService = new UserSkillService(_userSkillRepository, _skillRepository);
    }

    [Fact]
    public async Task ReplacingSkills_AddsNewOnesAndRemovesUnselectedOnes()
    {
        await _userSkillService.ReplaceSkillsAsync(PriyaId, [FirstAidId]);

        var skills = await _userSkillService.ReplaceSkillsAsync(PriyaId, [RegistrationId]);

        Assert.Equal("Registration", Assert.Single(skills).Name);
    }

    [Fact]
    public async Task AddingARetiredSkill_IsRejected()
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _userSkillService.ReplaceSkillsAsync(PriyaId, [RetiredSkillId]));

        Assert.Equal(ErrorCodes.SkillRetired, exception.ErrorCode);
    }

    [Fact]
    public async Task RetiredSkillTheUserAlreadyHolds_IsKept()
    {
        _userSkillRepository.SavedUserSkills.Add(new UserSkill
        {
            UserId = PriyaId,
            SkillId = RetiredSkillId,
            Skill = _skillRepository.SavedSkills.Single(skill => skill.Id == RetiredSkillId)
        });

        var skills = await _userSkillService.ReplaceSkillsAsync(PriyaId, [RetiredSkillId, FirstAidId]);

        Assert.Equal(["Fax Operator", "First Aid"], skills.Select(skill => skill.Name));
    }

    [Fact]
    public async Task UnknownSkill_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _userSkillService.ReplaceSkillsAsync(PriyaId, [99]));
    }
}
