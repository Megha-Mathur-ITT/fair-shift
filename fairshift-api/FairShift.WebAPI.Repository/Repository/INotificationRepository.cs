using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface INotificationRepository
{
    Task<List<Notification>> GetLatestForUserAsync(int userId, int maxCount);

    Task<int> CountUnreadAsync(int userId);
    Task<Notification?> FindForUserAsync(int notificationId, int userId);
    void Add(Notification notification);
    Task SaveChangesAsync();
}
