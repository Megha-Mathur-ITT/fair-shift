namespace FairShift.WebAPI.Service.Services.Notifications;

internal interface IUnderstaffedAlertService
{
    Task RaiseDueAlertsAsync(int eventId);
}
