using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Audit;

internal class AuditLogService : IAuditLogService
{
    private const int MaxListedLogs = 200;

    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<IReadOnlyList<AuditLogResponse>> GetLogsAsync(AuditLogQuery query)
    {
        var auditLogs = await _auditLogRepository.GetLatestAsync(query, MaxListedLogs);
        return auditLogs.Select(ToResponse).ToList();
    }

    private static AuditLogResponse ToResponse(AuditLog auditLog)
    {
        return new AuditLogResponse(
            auditLog.Id,
            auditLog.CreatedAt.AsUtc(),
            auditLog.ActorUserId,
            auditLog.ActorUser?.Name,
            auditLog.Action,
            auditLog.EntityType,
            auditLog.EntityId,
            auditLog.Details);
    }
}
