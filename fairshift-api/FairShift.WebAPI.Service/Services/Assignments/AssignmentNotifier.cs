using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Notifications;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentNotifier : IAssignmentNotifier
{
    private readonly INotificationService _notificationService;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly TimeProvider _timeProvider;

    public AssignmentNotifier(
        INotificationService notificationService,
        IEventMemberRepository eventMemberRepository,
        TimeProvider timeProvider)
    {
        _notificationService = notificationService;
        _eventMemberRepository = eventMemberRepository;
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
        return NotifyVolunteer(assignment, NotificationType.AssignmentCreated, NotificationMessages.AssignedTitle, body);
    }

    public Task NotifyRemovedAsync(Assignment assignment)
    {
        return NotifyVolunteer(
            assignment, NotificationType.DeclinedOrRemoved, NotificationMessages.RemovedTitle, ShiftBody(
                NotificationMessages.RemovedBody, assignment));
    }

    public async Task NotifyDeclinedAsync(Assignment assignment)
    {
        var shift = assignment.Shift;
        var body = string.Format(
            NotificationMessages.DeclinedBody,
            assignment.Volunteer.Name,
            shift.Title,
            shift.Event.Title,
            shift.StartTime,
            shift.EndTime);
        var coordinatorIds = await _eventMemberRepository.GetUserIdsWithRoleAsync(
            shift.EventId, EventRole.Coordinator);
        foreach (var coordinatorId in coordinatorIds)
        {
            await Notify(
                coordinatorId,
                assignment,
                NotificationType.DeclinedOrRemoved,
                NotificationMessages.DeclinedTitle,
                body);
        }
    }

    public Task NotifyExpiredAsync(Assignment assignment)
    {
        return NotifyVolunteer(
            assignment,
            NotificationType.AssignmentExpired,
            NotificationMessages.ExpiredTitle,
            ShiftBody(NotificationMessages.ExpiredBody, assignment));
    }

    private Task NotifyVolunteer(Assignment assignment, NotificationType type, string title, string body)
    {
        return Notify(assignment.VolunteerId, assignment, type, title, body);
    }

    private Task Notify(int userId, Assignment assignment, NotificationType type, string title, string body)
    {
        return _notificationService.NotifyAsync(new NewNotification(
            userId, type, title, body, nameof(Assignment), assignment.Id));
    }

    private static string ShiftBody(string template, Assignment assignment)
    {
        var shift = assignment.Shift;
        return string.Format(template, shift.Title, shift.Event.Title, shift.StartTime, shift.EndTime);
    }

    private DateTime ToLocalTime(DateTime utcTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(utcTime, _timeProvider.LocalTimeZone);
    }
}
