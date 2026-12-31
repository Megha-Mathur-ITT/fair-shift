namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record ShiftResponse(
    int ShiftId,
    int EventId,
    string Title,
    DateTime StartTime,
    DateTime EndTime,
    int? RequiredSkillId,
    string? RequiredSkillName,
    int Headcount,
    int ConfirmedCount,
    int PendingCount,
    bool IsCancelled
);
