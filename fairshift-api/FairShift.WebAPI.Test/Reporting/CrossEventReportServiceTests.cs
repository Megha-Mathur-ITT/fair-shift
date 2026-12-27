using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.Reporting;
using FairShift.WebAPI.Test.Assignments;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Reporting;

public class CrossEventReportServiceTests
{
    private const int RahulId = 11;
    private const int CharityVolunteerId = 31;

    private readonly TechFestScenario _scenario = new();
    private readonly Event _charityDrive = DemoEvents.CharityDrive();
    private readonly InMemoryNotificationRepository _notificationRepository = new();

    public CrossEventReportServiceTests()
    {
        _scenario.EventRepository.SavedEvents.Add(_charityDrive);
    }

    [Fact]
    public async Task S48_CrossEventReport_ShowsCoverageAndHoursAcrossEvents()
    {
        var techFestDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 2);
        var rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _scenario.Hold(techFestDesk, rahul);

        var charityShift = AddCharityShift();
        var charityVolunteer = AddCharityVolunteer();
        HoldOn(charityShift, charityVolunteer);

        var report = await Service().GetCrossEventReportAsync();

        Assert.Equal(2, report.Events.Count);

        var techFest = report.Events.Single(row => row.EventId == _scenario.TechFest.Id);
        Assert.Equal(2, techFest.RequiredPlaces);
        Assert.Equal(1, techFest.FilledPlaces);
        Assert.Equal(1, techFest.UnderstaffedShiftCount);
        Assert.Equal(4, Assert.Single(techFest.Volunteers).TotalHours);

        var charity = report.Events.Single(row => row.EventId == _charityDrive.Id);
        Assert.Equal(1, charity.RequiredPlaces);
        Assert.Equal(1, charity.FilledPlaces);
        Assert.Equal(0, charity.UnderstaffedShiftCount);
        Assert.Equal(3, Assert.Single(charity.Volunteers).TotalHours);
    }

    private Shift AddCharityShift()
    {
        var shift = new Shift
        {
            Id = 20,
            EventId = _charityDrive.Id,
            Event = _charityDrive,
            Title = "Welcome Desk",
            StartTime = new DateTime(2027, 1, 15, 10, 0, 0),
            EndTime = new DateTime(2027, 1, 15, 13, 0, 0),
            Headcount = 1
        };
        _scenario.ShiftRepository.SavedShifts.Add(shift);
        return shift;
    }

    private User AddCharityVolunteer()
    {
        var volunteer = new User
        {
            Id = CharityVolunteerId,
            Name = "Neha Kapoor",
            AccountStatus = AccountStatus.Active
        };
        var membership = new EventMember
        {
            EventId = _charityDrive.Id,
            Event = _charityDrive,
            UserId = volunteer.Id,
            User = volunteer,
            Role = EventRole.Volunteer
        };
        volunteer.EventMemberships.Add(membership);
        _scenario.MemberRepository.SavedMembers.Add(membership);
        _scenario.UserRepository.SavedUsers.Add(volunteer);
        return volunteer;
    }

    private static void HoldOn(Shift shift, User volunteer)
    {
        shift.Assignments.Add(new Assignment
        {
            Id = 200,
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = AssignmentStatus.Confirmed
        });
    }

    private CrossEventReportService Service()
    {
        var timeProvider = new FixedTimeProvider();
        var expiry = TestAssignmentExpiry.Create(
            _scenario.AssignmentRepository, _scenario.MemberRepository, timeProvider, _notificationRepository);
        var lifecycle = new EventLifecycle(_scenario.EventRepository, timeProvider);
        var coverage = new CoverageService(
            expiry,
            lifecycle,
            _scenario.ShiftRepository,
            new UnderstaffedAlertService(
                expiry,
                _scenario.ShiftRepository,
                _scenario.MemberRepository,
                _notificationRepository,
                new NotificationService(_notificationRepository, timeProvider, NullLogger<NotificationService>.Instance),
                timeProvider));
        var hours = new HoursReportService(expiry, lifecycle, _scenario.ShiftRepository, _scenario.UserRepository);
        return new CrossEventReportService(_scenario.EventRepository, lifecycle, coverage, hours);
    }
}
