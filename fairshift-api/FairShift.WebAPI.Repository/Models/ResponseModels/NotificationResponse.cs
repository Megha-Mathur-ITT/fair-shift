using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record NotificationResponse(
    int NotificationId,
    NotificationType Type,
    string Title,
    string Body,
    bool IsRead,
    DateTime CreatedAt
);
