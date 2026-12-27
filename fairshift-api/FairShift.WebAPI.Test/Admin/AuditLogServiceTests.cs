using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class AuditLogServiceTests
{
    private readonly InMemoryAuditLogRepository _auditLogRepository = new();
    private readonly AuditLogService _service;
    private readonly User _karan = new() { Id = 10, Name = "Karan Mehta" };
    private readonly User _rahul = new() { Id = 11, Name = "Rahul Sharma" };

    public AuditLogServiceTests()
    {
        _service = new AuditLogService(_auditLogRepository);
    }

    [Fact]
    public async Task S49_AuditLog_ListsNewestFirstWithActorName()
    {
        SavedLog(1, _karan, AuditActions.AssignmentCreated, hoursAgo: 3);
        SavedLog(2, _rahul, AuditActions.ShiftApplied, hoursAgo: 1);

        var logs = await _service.GetLogsAsync(new AuditLogQuery());

        Assert.Equal([AuditActions.ShiftApplied, AuditActions.AssignmentCreated], logs.Select(log => log.Action));
        Assert.Equal("Rahul Sharma", logs[0].ActorName);
        Assert.Equal("Karan Mehta", logs[1].ActorName);
    }

    [Fact]
    public async Task S49_AuditLog_FiltersByAction()
    {
        SavedLog(1, _karan, AuditActions.AssignmentCreated, hoursAgo: 2);
        SavedLog(2, _karan, AuditActions.AssignmentRemoved, hoursAgo: 1);

        var logs = await _service.GetLogsAsync(new AuditLogQuery { Action = AuditActions.AssignmentRemoved });

        var log = Assert.Single(logs);
        Assert.Equal(AuditActions.AssignmentRemoved, log.Action);
    }

    [Fact]
    public async Task S49_AuditLog_FiltersByActor()
    {
        SavedLog(1, _karan, AuditActions.AssignmentCreated, hoursAgo: 2);
        SavedLog(2, _rahul, AuditActions.ShiftApplied, hoursAgo: 1);

        var logs = await _service.GetLogsAsync(new AuditLogQuery { ActorUserId = _rahul.Id });

        var log = Assert.Single(logs);
        Assert.Equal(_rahul.Id, log.ActorUserId);
    }

    [Fact]
    public async Task S49_AuditLog_FiltersByDateRange()
    {
        SavedLog(1, _karan, AuditActions.AssignmentCreated, hoursAgo: 48);
        SavedLog(2, _karan, AuditActions.AssignmentAccepted, hoursAgo: 2);

        var from = DateOnly.FromDateTime(FixedTimeProvider.DefaultNow.UtcDateTime.AddDays(-1));
        var logs = await _service.GetLogsAsync(new AuditLogQuery { From = from });

        var log = Assert.Single(logs);
        Assert.Equal(AuditActions.AssignmentAccepted, log.Action);
    }

    [Fact]
    public async Task S49_AuditLog_IsEmptyWhenNothingMatchesTheFilter()
    {
        SavedLog(1, _karan, AuditActions.AssignmentCreated, hoursAgo: 1);

        var logs = await _service.GetLogsAsync(new AuditLogQuery { Action = AuditActions.AssignmentDeclined });

        Assert.Empty(logs);
    }

    private void SavedLog(long id, User actor, string action, int hoursAgo)
    {
        _auditLogRepository.SavedLogs.Add(new AuditLog
        {
            Id = id,
            ActorUserId = actor.Id,
            ActorUser = actor,
            Action = action,
            EntityType = nameof(Assignment),
            EntityId = id.ToString(),
            Details = "{}",
            CreatedAt = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(-hoursAgo)
        });
    }
}
