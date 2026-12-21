using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record ReactivationRequestResponse(
    int RequestId,
    int UserId,
    string UserName,
    string UserEmail,
    string? Message,
    ReactivationRequestStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string? AdminNote
);
