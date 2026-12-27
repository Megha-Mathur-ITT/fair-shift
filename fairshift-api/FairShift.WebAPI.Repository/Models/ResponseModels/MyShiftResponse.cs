using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record MyShiftResponse(
    int AssignmentId,
    int ShiftId,
    int EventId,
    string EventTitle,
    string Title,
    DateTime StartTime,
    DateTime EndTime,
    string? RequiredSkillName,
    AssignmentStatus Status,
    DateTime? ResponseDeadline,
    double Hours
);
