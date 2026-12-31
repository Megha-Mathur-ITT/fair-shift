using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using Microsoft.EntityFrameworkCore;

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

    public Task<List<AuditLog>> GetLatestAsync(AuditLogQuery query, int maxCount)
    {
        return Matching(query)
            .Include(auditLog => auditLog.ActorUser)
            .OrderByDescending(auditLog => auditLog.CreatedAt)
            .ThenByDescending(auditLog => auditLog.Id)
            .Take(maxCount)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<AuditLog> Matching(AuditLogQuery query)
    {
        var auditLogs = _dbContext.AuditLogs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            auditLogs = auditLogs.Where(auditLog => auditLog.Action == query.Action);
        }
        if (!string.IsNullOrWhiteSpace(query.EntityType))
        {
            auditLogs = auditLogs.Where(auditLog => auditLog.EntityType == query.EntityType);
        }
        if (query.ActorUserId is int actorUserId)
        {
            auditLogs = auditLogs.Where(auditLog => auditLog.ActorUserId == actorUserId);
        }
        if (query.From is DateOnly from)
        {
            var fromUtc = from.ToDateTime(TimeOnly.MinValue);
            auditLogs = auditLogs.Where(auditLog => auditLog.CreatedAt >= fromUtc);
        }
        if (query.To is DateOnly to)
        {
            var untilUtc = to.AddDays(1).ToDateTime(TimeOnly.MinValue);
            auditLogs = auditLogs.Where(auditLog => auditLog.CreatedAt < untilUtc);
        }

        return auditLogs;
    }
}
