using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

internal class AuditLogRepository : IAuditLogRepository
{
    private readonly FairShiftDbContext _dbContext;

    public AuditLogRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(AuditLog auditLog)
    {
        _dbContext.AuditLogs.Add(auditLog);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
