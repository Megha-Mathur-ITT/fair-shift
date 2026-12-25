using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IAuditLogRepository
{
    void Add(AuditLog auditLog);
    Task SaveChangesAsync();
}
