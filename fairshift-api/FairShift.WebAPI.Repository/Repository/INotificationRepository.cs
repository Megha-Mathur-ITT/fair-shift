using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface INotificationRepository
{
    Task<List<Notification>> GetLatestForUserAsync(int userId, int maxCount);

    Task<int> CountUnreadAsync(int userId);
    Task<Notification?> FindForUserAsync(int notificationId, int userId);
    Task<bool> HasRelatedAsync(int userId, NotificationType type, string relatedEntityType, int relatedEntityId);
    void Add(Notification notification);
    Task SaveChangesAsync();
}
