using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Notifications;

internal class UnderstaffedAlertService : IUnderstaffedAlertService
{
    public const int AlertLeadHours = 24;

    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IShiftRepository _shiftRepository;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationService _notificationService;
    private readonly TimeProvider _timeProvider;

    public UnderstaffedAlertService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IShiftRepository shiftRepository,
        IEventMemberRepository eventMemberRepository,
        INotificationRepository notificationRepository,
        INotificationService notificationService,
        TimeProvider timeProvider)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _shiftRepository = shiftRepository;
        _eventMemberRepository = eventMemberRepository;
        _notificationRepository = notificationRepository;
        _notificationService = notificationService;
        _timeProvider = timeProvider;
    }

    public async Task RaiseDueAlertsAsync(int eventId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();

        var now = _timeProvider.GetLocalNow().DateTime;
        var dueShifts = (await _shiftRepository.GetByEventAsync(eventId))
            .Where(shift => NeedsAlert(shift, now))
            .ToList();
        if (dueShifts.Count == 0)
        {
            return;
        }

        var coordinatorIds = await _eventMemberRepository.GetUserIdsWithRoleAsync(eventId, EventRole.Coordinator);
        foreach (var shift in dueShifts)
        {
            await NotifyCoordinatorsAsync(coordinatorIds, shift);
        }
    }

    private static bool NeedsAlert(Shift shift, DateTime now)
    {
        return !shift.IsCancelled
            && !shift.HasStartedBy(now)
            && shift.StartTime <= now.AddHours(AlertLeadHours)
            && shift.PlacesTaken() < shift.Headcount;
    }

    private async Task NotifyCoordinatorsAsync(IReadOnlyList<int> coordinatorIds, Shift shift)
    {
        foreach (var coordinatorId in coordinatorIds)
        {
            if (await AlreadyAlertedAsync(coordinatorId, shift.Id))
            {
                continue;
            }

            await NotifyCoordinatorAsync(coordinatorId, shift);
        }
    }

    private Task<bool> AlreadyAlertedAsync(int coordinatorId, int shiftId)
    {
        return _notificationRepository.HasRelatedAsync(
            coordinatorId, NotificationType.UnderstaffedAlert, nameof(Shift), shiftId);
    }

    private Task NotifyCoordinatorAsync(int coordinatorId, Shift shift)
    {
        var body = string.Format(
            NotificationMessages.UnderstaffedBody,
            shift.Title,
            shift.Event.Title,
            shift.StartTime,
            shift.PlacesTaken(),
            shift.Headcount);
        return _notificationService.NotifyAsync(new NewNotification(
            coordinatorId,
            NotificationType.UnderstaffedAlert,
            NotificationMessages.UnderstaffedTitle,
            body,
            nameof(Shift),
            shift.Id));
    }
}
