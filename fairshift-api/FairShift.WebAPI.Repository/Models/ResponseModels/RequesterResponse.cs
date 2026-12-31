namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record RequesterResponse(int UserId, string Name, string Email, IReadOnlyList<string> SkillNames);
