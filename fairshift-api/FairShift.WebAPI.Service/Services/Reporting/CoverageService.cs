using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Notifications;

namespace FairShift.WebAPI.Service.Services.Reporting;

internal class CoverageService : ICoverageService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnderstaffedAlertService _understaffedAlertService;

    public CoverageService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IEventLifecycle eventLifecycle,
        IShiftRepository shiftRepository,
        IUnderstaffedAlertService understaffedAlertService)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _eventLifecycle = eventLifecycle;
        _shiftRepository = shiftRepository;
        _understaffedAlertService = understaffedAlertService;
    }

    public async Task<EventCoverageResponse> GetCoverageAsync(int eventId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var @event = await _eventLifecycle.GetCurrentAsync(eventId);
        await _understaffedAlertService.RaiseDueAlertsAsync(eventId);

        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        return CoverageMappings.ToEventCoverage(@event, shifts);
    }
}
