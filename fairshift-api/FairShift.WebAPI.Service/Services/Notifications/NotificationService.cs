using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;
using Microsoft.Extensions.Logging;

namespace FairShift.WebAPI.Service.Services.Notifications;

internal class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        INotificationRepository notificationRepository,
        TimeProvider timeProvider,
        ILogger<NotificationService> logger)
    {
        _notificationRepository = notificationRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task NotifyAsync(NewNotification notification)
    {
        _notificationRepository.Add(new Notification
        {
            UserId = notification.UserId,
            Type = notification.Type,
            Title = notification.Title,
            Body = notification.Body,
            RelatedEntityType = notification.RelatedEntityType,
            RelatedEntityId = notification.RelatedEntityId,
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        });
        await _notificationRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Notification {Type} sent to user {UserId}: {Body}",
            notification.Type,
            notification.UserId,
            notification.Body);
    }
}
