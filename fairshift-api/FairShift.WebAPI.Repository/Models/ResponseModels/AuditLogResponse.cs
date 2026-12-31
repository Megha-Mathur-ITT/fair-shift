namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AuditLogResponse(
    long AuditLogId,
    DateTime CreatedAt,
    int? ActorUserId,
    string? ActorName,
    string Action,
    string EntityType,
    string EntityId,
    string? Details
);
