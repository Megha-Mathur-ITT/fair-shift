using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Notifications;

internal record NewNotification(
    int UserId,
    NotificationType Type,
    string Title,
    string Body,
    string RelatedEntityType,
    int RelatedEntityId);
