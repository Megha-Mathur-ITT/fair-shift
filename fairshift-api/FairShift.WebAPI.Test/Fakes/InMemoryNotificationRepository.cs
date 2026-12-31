using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryNotificationRepository : INotificationRepository
{
    private readonly List<Notification> _pendingNotifications = [];

    public List<Notification> SavedNotifications { get; } = [];

    public Task<List<Notification>> GetLatestForUserAsync(int userId, int maxCount) =>
        Task.FromResult(SavedNotifications
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .Take(maxCount)
            .ToList());

    public Task<int> CountUnreadAsync(int userId) =>
        Task.FromResult(SavedNotifications.Count(notification => notification.UserId == userId && !notification.IsRead));

    public Task<Notification?> FindForUserAsync(int notificationId, int userId) =>
        Task.FromResult(SavedNotifications.FirstOrDefault(notification =>
            notification.Id == notificationId && notification.UserId == userId));

    public Task<bool> HasRelatedAsync(
        int userId, NotificationType type, string relatedEntityType, int relatedEntityId) =>
        Task.FromResult(SavedNotifications.Any(notification =>
            notification.UserId == userId
            && notification.Type == type
            && notification.RelatedEntityType == relatedEntityType
            && notification.RelatedEntityId == relatedEntityId));

    public void Add(Notification notification) => _pendingNotifications.Add(notification);

    public Task SaveChangesAsync()
    {
        foreach (var notification in _pendingNotifications)
        {
            notification.Id = SavedNotifications.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            SavedNotifications.Add(notification);
        }

        _pendingNotifications.Clear();
        return Task.CompletedTask;
    }
}
