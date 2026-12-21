namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record SkillResponse(
    int SkillId,
    string Name,
    string Code,
    bool IsActive
);
