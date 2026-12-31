namespace FairShift.WebAPI.Service.Services.Notifications;

internal interface IShiftReminderService
{
    Task RaiseDueRemindersAsync(int volunteerId);
}
