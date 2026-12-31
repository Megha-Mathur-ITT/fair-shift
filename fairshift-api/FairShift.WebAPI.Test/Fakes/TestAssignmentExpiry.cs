using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Notifications;
using Microsoft.Extensions.Logging.Abstractions;

namespace FairShift.WebAPI.Test.Fakes;

internal static class TestAssignmentExpiry
{
    public static PendingAssignmentExpiry Create(
        InMemoryAssignmentRepository assignmentRepository,
        InMemoryEventMemberRepository memberRepository,
        TimeProvider timeProvider,
        InMemoryNotificationRepository? notificationRepository = null)
    {
        var notifications = notificationRepository ?? new InMemoryNotificationRepository();
        var notifier = new AssignmentNotifier(
            new NotificationService(notifications, timeProvider, NullLogger<NotificationService>.Instance),
            memberRepository,
            timeProvider);
        return new PendingAssignmentExpiry(assignmentRepository, notifier, timeProvider);
    }
}
