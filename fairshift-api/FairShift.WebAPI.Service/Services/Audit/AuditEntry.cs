namespace FairShift.WebAPI.Service.Services.Audit;

internal record AuditEntry(int ActorUserId, string Action, string EntityType, int EntityId, object Details);
