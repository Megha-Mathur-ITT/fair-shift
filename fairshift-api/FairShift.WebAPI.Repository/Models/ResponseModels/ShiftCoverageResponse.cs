namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record ShiftCoverageResponse(
    int ShiftId,
    string Title,
    DateTime StartTime,
    DateTime EndTime,
    string? RequiredSkillName,
    int Headcount,
    int FilledCount,
    int ConfirmedCount,
    int PendingCount,
    bool IsUnderstaffed);
