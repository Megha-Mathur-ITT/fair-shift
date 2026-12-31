using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Test.Assignments;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Notifications;

public class NotificationInboxServiceTests
{
    private const int RahulId = 11;
    private const int PriyaId = 13;

    private readonly InMemoryNotificationRepository _notificationRepository = new();
    private readonly NotificationInboxService _service;

    public NotificationInboxServiceTests()
    {
        _service = new NotificationInboxService(_notificationRepository, new IdleShiftReminderService());
    }

    [Fact]
    public async Task S42_MyNotifications_AreNewestFirstAndOnlyMine()
    {
        SavedNotification(1, RahulId, "Older", minutesAgo: 30);
        SavedNotification(2, RahulId, "Newer", minutesAgo: 5);
        SavedNotification(3, PriyaId, "Someone else's", minutesAgo: 1);

        var notifications = await _service.GetMyNotificationsAsync(RahulId);

        Assert.Equal(["Newer", "Older"], notifications.Select(notification => notification.Title));
    }

    [Fact]
    public async Task UnreadCount_IgnoresReadNotifications()
    {
        SavedNotification(1, RahulId, "Unread");
        SavedNotification(2, RahulId, "Read").IsRead = true;

        var unread = await _service.CountMyUnreadAsync(RahulId);

        Assert.Equal(1, unread.UnreadCount);
    }

    [Fact]
    public async Task MarkingAsRead_DropsItFromTheUnreadCount()
    {
        SavedNotification(1, RahulId, "New shift assignment");

        await _service.MarkAsReadAsync(1, RahulId);

        Assert.Equal(0, (await _service.CountMyUnreadAsync(RahulId)).UnreadCount);
    }

    [Fact]
    public async Task S43_UnreadCount_IncludesAReminderRaisedOnRead()
    {
        var scenario = new TechFestScenario();
        var rahul = scenario.AddVolunteer(RahulId, "Rahul Sharma", TechFestScenario.Registration);
        var soon = scenario.AddShift(1, "Registration Desk AM", 9, 13, TechFestScenario.Registration);
        var start = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(6);
        soon.StartTime = start;
        soon.EndTime = start.AddHours(4);
        scenario.Hold(soon, rahul);

        var inbox = new NotificationInboxService(
            _notificationRepository,
            TestShiftReminder.Create(scenario, _notificationRepository, new FixedTimeProvider()));

        var unread = await inbox.CountMyUnreadAsync(RahulId);

        Assert.Equal(1, unread.UnreadCount);
        Assert.Equal(NotificationType.ShiftReminder, Assert.Single(_notificationRepository.SavedNotifications).Type);
    }

    [Fact]
    public async Task SomeoneElsesNotification_CannotBeMarkedAsRead()
    {
        SavedNotification(1, PriyaId, "Priya's assignment");

        await Assert.ThrowsAsync<NotFoundException>(() => _service.MarkAsReadAsync(1, RahulId));
    }

    private Notification SavedNotification(int id, int userId, string title, int minutesAgo = 0)
    {
        var notification = new Notification
        {
            Id = id,
            UserId = userId,
            Type = NotificationType.AssignmentCreated,
            Title = title,
            Body = title,
            CreatedAt = FixedTimeProvider.DefaultNow.UtcDateTime.AddMinutes(-minutesAgo)
        };
        _notificationRepository.SavedNotifications.Add(notification);
        return notification;
    }
}
