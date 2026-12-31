namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AssignmentCandidateResponse(
    int VolunteerId,
    string Name,
    IReadOnlyList<string> SkillNames,
    bool CanBeAssigned,
    IReadOnlyList<string> Reasons
);
