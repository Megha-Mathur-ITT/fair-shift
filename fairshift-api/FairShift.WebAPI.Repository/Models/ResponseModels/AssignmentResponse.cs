using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AssignmentResponse(
    int AssignmentId,
    int ShiftId,
    int VolunteerId,
    string VolunteerName,
    AssignmentStatus Status,
    DateTime CreatedAt,
    DateTime? ResponseDeadline
);
