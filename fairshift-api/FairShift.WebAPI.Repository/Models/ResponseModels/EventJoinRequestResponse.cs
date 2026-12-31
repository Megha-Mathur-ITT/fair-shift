using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventJoinRequestResponse(
    int RequestId,
    int EventId,
    string EventTitle,
    RequesterResponse Requester,
    string? Message,
    ReviewStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string? ReviewNote
);
