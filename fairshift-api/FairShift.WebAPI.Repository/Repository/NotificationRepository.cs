using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class NotificationRepository : INotificationRepository
{
    private readonly FairShiftDbContext _dbContext;

    public NotificationRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Notification>> GetLatestForUserAsync(int userId, int maxCount)
    {
        return _dbContext.Notifications
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .Take(maxCount)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<int> CountUnreadAsync(int userId)
    {
        return _dbContext.Notifications.CountAsync(notification => notification.UserId == userId && !notification.IsRead);
    }

    public Task<Notification?> FindForUserAsync(int notificationId, int userId)
    {
        return _dbContext.Notifications.FirstOrDefaultAsync(notification =>
            notification.Id == notificationId && notification.UserId == userId);
    }

    public Task<bool> HasRelatedAsync(
        int userId, NotificationType type, string relatedEntityType, int relatedEntityId)
    {
        return _dbContext.Notifications.AnyAsync(notification =>
            notification.UserId == userId
            && notification.Type == type
            && notification.RelatedEntityType == relatedEntityType
            && notification.RelatedEntityId == relatedEntityId);
    }

    public void Add(Notification notification)
    {
        _dbContext.Notifications.Add(notification);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
