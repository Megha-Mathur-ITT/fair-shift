using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Notifications;

public interface INotificationInboxService
{
    Task<IReadOnlyList<NotificationResponse>> GetMyNotificationsAsync(int userId);
    Task<UnreadCountResponse> CountMyUnreadAsync(int userId);
    Task MarkAsReadAsync(int notificationId, int userId);
}
