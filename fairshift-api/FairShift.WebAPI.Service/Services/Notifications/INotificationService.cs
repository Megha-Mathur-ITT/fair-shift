namespace FairShift.WebAPI.Service.Services.Notifications;

internal interface INotificationService
{
    Task NotifyAsync(NewNotification notification);
}
