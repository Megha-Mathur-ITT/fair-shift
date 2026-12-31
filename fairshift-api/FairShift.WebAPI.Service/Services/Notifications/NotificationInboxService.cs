using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Notifications;

internal class NotificationInboxService : INotificationInboxService
{
    private const int MaxListedNotifications = 50;

    private readonly INotificationRepository _notificationRepository;
    private readonly IShiftReminderService _shiftReminderService;

    public NotificationInboxService(
        INotificationRepository notificationRepository,
        IShiftReminderService shiftReminderService)
    {
        _notificationRepository = notificationRepository;
        _shiftReminderService = shiftReminderService;
    }

    public async Task<IReadOnlyList<NotificationResponse>> GetMyNotificationsAsync(int userId)
    {
        await _shiftReminderService.RaiseDueRemindersAsync(userId);
        var notifications = await _notificationRepository.GetLatestForUserAsync(userId, MaxListedNotifications);
        return notifications.Select(ToResponse).ToList();
    }

    public async Task<UnreadCountResponse> CountMyUnreadAsync(int userId)
    {
        await _shiftReminderService.RaiseDueRemindersAsync(userId);
        return new UnreadCountResponse(await _notificationRepository.CountUnreadAsync(userId));
    }

    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _notificationRepository.FindForUserAsync(notificationId, userId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.NotificationNotFound, notificationId));
        if (notification.IsRead)
        {
            return;
        }

        notification.IsRead = true;
        await _notificationRepository.SaveChangesAsync();
    }

    private static NotificationResponse ToResponse(Notification notification)
    {
        return new NotificationResponse(
            notification.Id,
            notification.Type,
            notification.Title,
            notification.Body,
            notification.IsRead,
            notification.CreatedAt.AsUtc());
    }
}
