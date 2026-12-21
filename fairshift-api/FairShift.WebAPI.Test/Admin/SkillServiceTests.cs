using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Skills;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class SkillServiceTests
{
    private const int FirstAidId = 1;
    private const int RegistrationId = 2;

    private readonly InMemorySkillRepository _skillRepository = new();
    private readonly SkillService _skillService;

    public SkillServiceTests()
    {
        _skillRepository.SavedSkills.AddRange([
            new Skill { Id = FirstAidId, Name = "First Aid", Code = "FIRST_AID", IsActive = true },
            new Skill { Id = RegistrationId, Name = "Registration", Code = "REGISTRATION", IsActive = true }
        ]);
        _skillService = new SkillService(_skillRepository, new FixedTimeProvider());
    }

    [Fact]
    public async Task S10_AdminAddsSkill_ItBecomesAvailable()
    {
        var created = await _skillService.CreateSkillAsync(
            new CreateSkillRequest { Name = " Sound & Stage ", Code = "sound_stage" });

        Assert.Equal("Sound & Stage", created.Name);
        Assert.Equal("SOUND_STAGE", created.Code);
        Assert.Contains(await _skillService.GetActiveSkillsAsync(), skill => skill.SkillId == created.SkillId);
    }

    [Theory]
    [InlineData("Medical", "first_aid")]
    [InlineData("first aid", "MEDICAL")]
    public async Task S10_DuplicateCodeOrName_IsRejected(string name, string code)
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _skillService.CreateSkillAsync(new CreateSkillRequest { Name = name, Code = code }));

        Assert.Equal(ErrorCodes.SkillAlreadyExists, exception.ErrorCode);
        Assert.Equal(2, _skillRepository.SavedSkills.Count);
    }

    [Fact]
    public async Task S11_RetiredSkill_IsHiddenFromActiveListButKeptForExistingShifts()
    {
        var retired = await _skillService.UpdateSkillAsync(FirstAidId, Retire("First Aid"));

        Assert.False(retired.IsActive);
        Assert.Equal("FIRST_AID", retired.Code);
        Assert.DoesNotContain(await _skillService.GetActiveSkillsAsync(), skill => skill.SkillId == FirstAidId);
        Assert.Contains(await _skillService.GetAllSkillsAsync(), skill => skill.SkillId == FirstAidId);
    }

    [Fact]
    public async Task RenamingToAnotherSkillsName_IsRejected()
    {
        var renameToRegistration = new UpdateSkillRequest { Name = "Registration", IsActive = true };

        await Assert.ThrowsAsync<ConflictException>(
            () => _skillService.UpdateSkillAsync(FirstAidId, renameToRegistration));
    }

    [Fact]
    public async Task UnknownSkill_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _skillService.UpdateSkillAsync(999, Retire("Anything")));
    }

    private static UpdateSkillRequest Retire(string name) => new() { Name = name, IsActive = false };
}
