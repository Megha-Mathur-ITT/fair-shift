using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryAuditLogRepository : IAuditLogRepository
{
    private readonly List<AuditLog> _pendingLogs = [];

    public List<AuditLog> SavedLogs { get; } = [];

    public void Add(AuditLog auditLog) => _pendingLogs.Add(auditLog);

    public Task<List<AuditLog>> GetLatestAsync(AuditLogQuery query, int maxCount) =>
        Task.FromResult(SavedLogs
            .Where(auditLog => Matches(auditLog, query))
            .OrderByDescending(auditLog => auditLog.CreatedAt)
            .ThenByDescending(auditLog => auditLog.Id)
            .Take(maxCount)
            .ToList());

    public Task SaveChangesAsync()
    {
        foreach (var auditLog in _pendingLogs)
        {
            auditLog.Id = SavedLogs.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            SavedLogs.Add(auditLog);
        }

        _pendingLogs.Clear();
        return Task.CompletedTask;
    }

    private static bool Matches(AuditLog auditLog, AuditLogQuery query)
    {
        return MatchesText(auditLog.Action, query.Action)
            && MatchesText(auditLog.EntityType, query.EntityType)
            && (query.ActorUserId is null || auditLog.ActorUserId == query.ActorUserId)
            && (query.From is null || DateOnly.FromDateTime(auditLog.CreatedAt) >= query.From)
            && (query.To is null || DateOnly.FromDateTime(auditLog.CreatedAt) <= query.To);
    }

    private static bool MatchesText(string value, string? filter)
    {
        return string.IsNullOrWhiteSpace(filter) || value == filter;
    }
}
