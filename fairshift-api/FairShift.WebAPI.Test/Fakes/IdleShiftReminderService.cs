using FairShift.WebAPI.Service.Services.Notifications;

namespace FairShift.WebAPI.Test.Fakes;

internal class IdleShiftReminderService : IShiftReminderService
{
    public Task RaiseDueRemindersAsync(int volunteerId) => Task.CompletedTask;
}
