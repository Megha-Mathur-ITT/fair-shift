using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;

namespace FairShift.WebAPI.Service.Services.Notifications;

internal class ShiftReminderService : IShiftReminderService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IRuleSettingsService _ruleSettingsService;
    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationService _notificationService;
    private readonly TimeProvider _timeProvider;

    public ShiftReminderService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IAssignmentRepository assignmentRepository,
        IRuleSettingsService ruleSettingsService,
        INotificationRepository notificationRepository,
        INotificationService notificationService,
        TimeProvider timeProvider)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _assignmentRepository = assignmentRepository;
        _ruleSettingsService = ruleSettingsService;
        _notificationRepository = notificationRepository;
        _notificationService = notificationService;
        _timeProvider = timeProvider;
    }

    public async Task RaiseDueRemindersAsync(int volunteerId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();

        var leadHours = (await _ruleSettingsService.GetRuleSettingsAsync()).ReminderLeadHours;
        var now = _timeProvider.GetLocalNow().DateTime;
        var dueAssignments = (await _assignmentRepository.GetActiveForVolunteerAsync(volunteerId))
            .Where(assignment => NeedsReminder(assignment, now, leadHours))
            .ToList();

        foreach (var assignment in dueAssignments)
        {
            await RemindOnceAsync(assignment);
        }
    }

    private static bool NeedsReminder(Assignment assignment, DateTime now, int leadHours)
    {
        return assignment.Status == AssignmentStatus.Confirmed
            && !assignment.Shift.HasStartedBy(now)
            && assignment.Shift.StartTime <= now.AddHours(leadHours);
    }

    private async Task RemindOnceAsync(Assignment assignment)
    {
        if (await AlreadyRemindedAsync(assignment))
        {
            return;
        }

        await SendReminderAsync(assignment);
    }

    private Task<bool> AlreadyRemindedAsync(Assignment assignment)
    {
        return _notificationRepository.HasRelatedAsync(
            assignment.VolunteerId, NotificationType.ShiftReminder, nameof(Assignment), assignment.Id);
    }

    private Task SendReminderAsync(Assignment assignment)
    {
        var shift = assignment.Shift;
        var body = string.Format(
            NotificationMessages.ReminderBody,
            shift.Title,
            shift.Event.Title,
            shift.StartTime);
        return _notificationService.NotifyAsync(new NewNotification(
            assignment.VolunteerId,
            NotificationType.ShiftReminder,
            NotificationMessages.ReminderTitle,
            body,
            nameof(Assignment),
            assignment.Id));
    }
}
