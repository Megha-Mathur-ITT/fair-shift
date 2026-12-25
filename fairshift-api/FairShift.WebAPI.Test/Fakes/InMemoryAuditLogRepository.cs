using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryAuditLogRepository : IAuditLogRepository
{
    private readonly List<AuditLog> _pendingLogs = [];

    public List<AuditLog> SavedLogs { get; } = [];

    public void Add(AuditLog auditLog) => _pendingLogs.Add(auditLog);

    public Task SaveChangesAsync()
    {
        SavedLogs.AddRange(_pendingLogs);
        _pendingLogs.Clear();
        return Task.CompletedTask;
    }
}
