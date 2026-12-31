using System.Globalization;
using FairShift.WebAPI.Repository.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Test.Assignments;
using FairShift.WebAPI.Test.Fakes;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Notifications;

public class ShiftReminderServiceTests
{
    private const int RahulId = 11;
    private const int PriyaId = 13;

    private readonly TechFestScenario _scenario = new();
    private readonly InMemoryNotificationRepository _notificationRepository = new();
    private readonly User _rahul;
    private readonly User _priya;

    public ShiftReminderServiceTests()
    {
        _rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);
    }

    [Fact]
    public async Task S43_ConfirmedVolunteer_GetsAReminderWhenTheShiftStartsWithinLeadHours()
    {
        var soon = ShiftStartingInHours(1, "Registration Desk AM", hoursFromNow: 6);
        var assignment = _scenario.Hold(soon, _rahul);

        await Service().RaiseDueRemindersAsync(RahulId);

        var reminder = Assert.Single(_notificationRepository.SavedNotifications);
        Assert.Equal(RahulId, reminder.UserId);
        Assert.Equal(NotificationType.ShiftReminder, reminder.Type);
        Assert.Equal(assignment.Id, reminder.RelatedEntityId);
        Assert.Contains("Registration Desk AM", reminder.Body);
        Assert.Contains("Tech Fest 2027", reminder.Body);
    }

    [Fact]
    public async Task S43_PendingAssignment_DoesNotGetAReminder()
    {
        var soon = ShiftStartingInHours(1, "Registration Desk AM", hoursFromNow: 6);
        _scenario.Hold(soon, _rahul, AssignmentStatus.Pending);

        await Service().RaiseDueRemindersAsync(RahulId);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S43_ConfirmedShiftStartingAfterLeadHours_DoesNotRemind()
    {
        var later = _scenario.AddShift(1, "Hospitality Desk", 9, 13, Registration);
        _scenario.Hold(later, _rahul);

        await Service().RaiseDueRemindersAsync(RahulId);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S43_StartedShift_DoesNotRemind()
    {
        var started = ShiftStartingInHours(1, "Morning Setup", hoursFromNow: -1);
        _scenario.Hold(started, _rahul);

        await Service().RaiseDueRemindersAsync(RahulId);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S43_SecondRead_DoesNotSendADuplicateReminder()
    {
        var soon = ShiftStartingInHours(1, "Registration Desk AM", hoursFromNow: 6);
        _scenario.Hold(soon, _rahul);

        var reminders = Service();
        await reminders.RaiseDueRemindersAsync(RahulId);
        await reminders.RaiseDueRemindersAsync(RahulId);

        Assert.Single(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S43_CustomReminderLeadHours_AreHonoured()
    {
        SetReminderLeadHours(4);
        var soon = ShiftStartingInHours(1, "Registration Desk AM", hoursFromNow: 6);
        _scenario.Hold(soon, _rahul);

        await Service().RaiseDueRemindersAsync(RahulId);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S43_ReminderIsOnlyForTheConfirmedVolunteer()
    {
        var soon = ShiftStartingInHours(1, "First-aid Desk", hoursFromNow: 6);
        _scenario.Hold(soon, _priya);

        await Service().RaiseDueRemindersAsync(RahulId);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    private Shift ShiftStartingInHours(int id, string title, int hoursFromNow)
    {
        var shift = _scenario.AddShift(id, title, 9, 13, Registration);
        var start = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(hoursFromNow);
        shift.StartTime = start;
        shift.EndTime = start.AddHours(4);
        return shift;
    }

    private void SetReminderLeadHours(int hours)
    {
        _scenario.RuleSettingRepository.SavedSettings.Add(new RuleSetting
        {
            Key = RuleSettingKeys.ReminderLeadHours,
            Value = hours.ToString(CultureInfo.InvariantCulture)
        });
    }

    private ShiftReminderService Service()
    {
        return TestShiftReminder.Create(_scenario, _notificationRepository, new FixedTimeProvider());
    }
}
