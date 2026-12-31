using System.Globalization;
using System.Text.Json;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Audit;

internal class AuditTrail : IAuditTrail
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly TimeProvider _timeProvider;

    public AuditTrail(IAuditLogRepository auditLogRepository, TimeProvider timeProvider)
    {
        _auditLogRepository = auditLogRepository;
        _timeProvider = timeProvider;
    }

    public async Task RecordAsync(AuditEntry entry)
    {
        _auditLogRepository.Add(new AuditLog
        {
            ActorUserId = entry.ActorUserId,
            Action = entry.Action,
            EntityType = entry.EntityType,
            EntityId = entry.EntityId.ToString(CultureInfo.InvariantCulture),
            Details = JsonSerializer.Serialize(entry.Details),
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        });
        await _auditLogRepository.SaveChangesAsync();
    }
}
