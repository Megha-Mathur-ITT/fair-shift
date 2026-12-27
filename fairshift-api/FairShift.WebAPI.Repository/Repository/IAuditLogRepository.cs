using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;

namespace FairShift.WebAPI.Repository.Repository;

public interface IAuditLogRepository
{
    void Add(AuditLog auditLog);
    Task<List<AuditLog>> GetLatestAsync(AuditLogQuery query, int maxCount);
    Task SaveChangesAsync();
}
