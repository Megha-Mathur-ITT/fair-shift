using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Notifications;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentNotifier : IAssignmentNotifier
{
    private readonly INotificationService _notificationService;
    private readonly TimeProvider _timeProvider;

    public AssignmentNotifier(INotificationService notificationService, TimeProvider timeProvider)
    {
        _notificationService = notificationService;
        _timeProvider = timeProvider;
    }

    public Task NotifyAssignedAsync(Assignment assignment)
    {
        var shift = assignment.Shift;
        var body = string.Format(
            NotificationMessages.AssignedBody,
            shift.Title,
            shift.Event.Title,
            shift.StartTime,
            shift.EndTime,
            ToLocalTime(assignment.ResponseDeadline!.Value));
        return Notify(assignment, NotificationType.AssignmentCreated, NotificationMessages.AssignedTitle, body);
    }

    public Task NotifyRemovedAsync(Assignment assignment)
    {
        var shift = assignment.Shift;
        var body = string.Format(
            NotificationMessages.RemovedBody, shift.Title, shift.Event.Title, shift.StartTime, shift.EndTime);
        return Notify(assignment, NotificationType.DeclinedOrRemoved, NotificationMessages.RemovedTitle, body);
    }

    private Task Notify(Assignment assignment, NotificationType type, string title, string body)
    {
        return _notificationService.NotifyAsync(new NewNotification(
            assignment.VolunteerId, type, title, body, nameof(Assignment), assignment.Id));
    }

    private DateTime ToLocalTime(DateTime utcTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(utcTime, _timeProvider.LocalTimeZone);
    }
}
