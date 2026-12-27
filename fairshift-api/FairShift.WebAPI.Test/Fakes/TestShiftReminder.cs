using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Test.Assignments;
using Microsoft.Extensions.Logging.Abstractions;

namespace FairShift.WebAPI.Test.Fakes;

internal static class TestShiftReminder
{
    public static ShiftReminderService Create(
        TechFestScenario scenario,
        InMemoryNotificationRepository notificationRepository,
        TimeProvider timeProvider)
    {
        var expiry = TestAssignmentExpiry.Create(
            scenario.AssignmentRepository, scenario.MemberRepository, timeProvider, notificationRepository);
        return new ShiftReminderService(
            expiry,
            scenario.AssignmentRepository,
            new RuleSettingsService(scenario.RuleSettingRepository, timeProvider),
            notificationRepository,
            new NotificationService(notificationRepository, timeProvider, NullLogger<NotificationService>.Instance),
            timeProvider);
    }
}
