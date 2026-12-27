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

public class CoverageServiceTests
{
    private const int KaranId = 10;
    private const int RahulId = 11;
    private const int PriyaId = 13;

    private readonly TechFestScenario _scenario = new();
    private readonly InMemoryNotificationRepository _notificationRepository = new();
    private readonly User _rahul;
    private readonly User _priya;

    public CoverageServiceTests()
    {
        AddCoordinator();
        _rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);
    }

    [Fact]
    public async Task S45_Coverage_ShowsFilledVersusRequiredAndMarksUnderstaffedShifts()
    {
        var openDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 3);
        var fullDesk = _scenario.AddShift(2, "First-aid Desk", 9, 13, FirstAid, headcount: 1);
        var cancelled = _scenario.AddShift(3, "Cancelled Desk", 14, 18, Registration, headcount: 2);
        cancelled.IsCancelled = true;
        _scenario.Hold(openDesk, _rahul);
        _scenario.Hold(fullDesk, _priya);

        var coverage = await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        Assert.Equal(4, coverage.RequiredPlaces);
        Assert.Equal(2, coverage.FilledPlaces);
        Assert.Equal(1, coverage.UnderstaffedShiftCount);

        var open = coverage.Shifts.Single(shift => shift.Title == "Registration Desk AM");
        Assert.Equal(1, open.FilledCount);
        Assert.Equal(3, open.Headcount);
        Assert.True(open.IsUnderstaffed);

        var filled = coverage.Shifts.Single(shift => shift.Title == "First-aid Desk");
        Assert.Equal(1, filled.FilledCount);
        Assert.False(filled.IsUnderstaffed);

        Assert.DoesNotContain(coverage.Shifts, shift => shift.Title == "Cancelled Desk");
    }

    [Fact]
    public async Task S45_PendingPlaces_CountAsFilled()
    {
        var desk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 2);
        _scenario.Hold(desk, _rahul, AssignmentStatus.Pending);

        var coverage = await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        var row = Assert.Single(coverage.Shifts);
        Assert.Equal(1, row.FilledCount);
        Assert.Equal(1, row.PendingCount);
        Assert.True(row.IsUnderstaffed);
    }

    [Fact]
    public async Task S54_ExpiredPending_ReopensThePlaceOnCoverage()
    {
        var desk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        var overdue = _scenario.Hold(desk, _rahul, AssignmentStatus.Pending);
        overdue.ResponseDeadline = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(-1);

        var coverage = await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        var row = Assert.Single(coverage.Shifts);
        Assert.Equal(0, row.FilledCount);
        Assert.True(row.IsUnderstaffed);
        Assert.Equal(AssignmentStatus.Expired, overdue.Status);
    }

    [Fact]
    public async Task S44_UnderstaffedShiftStartingWithin24Hours_AlertsTheCoordinator()
    {
        var soon = ShiftStartingInHours(1, "Gate Crowd Control", hoursFromNow: 6, headcount: 2);
        _scenario.Hold(soon, _rahul);

        await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        var alert = Assert.Single(_notificationRepository.SavedNotifications);
        Assert.Equal(KaranId, alert.UserId);
        Assert.Equal(NotificationType.UnderstaffedAlert, alert.Type);
        Assert.Contains("Gate Crowd Control", alert.Body);
        Assert.Contains("1 of 2", alert.Body);
    }

    [Fact]
    public async Task S44_FilledShiftStartingWithin24Hours_DoesNotAlert()
    {
        var soon = ShiftStartingInHours(1, "First-aid Desk", hoursFromNow: 6, headcount: 1);
        _scenario.Hold(soon, _priya);

        await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S44_UnderstaffedShiftStartingAfter24Hours_DoesNotAlert()
    {
        _scenario.AddShift(1, "Hospitality Desk", 9, 13, Registration, headcount: 2);

        await CoverageService().GetCoverageAsync(_scenario.TechFest.Id);

        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S44_SecondCoverageRead_DoesNotSendADuplicateAlert()
    {
        ShiftStartingInHours(1, "Gate Crowd Control", hoursFromNow: 6, headcount: 2);

        var coverage = CoverageService();
        await coverage.GetCoverageAsync(_scenario.TechFest.Id);
        await coverage.GetCoverageAsync(_scenario.TechFest.Id);

        Assert.Single(_notificationRepository.SavedNotifications);
    }

    private Shift ShiftStartingInHours(int id, string title, int hoursFromNow, int headcount)
    {
        var shift = _scenario.AddShift(id, title, 9, 13, headcount: headcount);
        var start = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(hoursFromNow);
        shift.StartTime = start;
        shift.EndTime = start.AddHours(4);
        return shift;
    }

    private void AddCoordinator()
    {
        _scenario.MemberRepository.SavedMembers.Add(new EventMember
        {
            EventId = _scenario.TechFest.Id,
            UserId = KaranId,
            Role = EventRole.Coordinator
        });
    }

    private CoverageService CoverageService()
    {
        var timeProvider = new FixedTimeProvider();
        var expiry = TestAssignmentExpiry.Create(
            _scenario.AssignmentRepository, _scenario.MemberRepository, timeProvider, _notificationRepository);
        var alerts = new UnderstaffedAlertService(
            expiry,
            _scenario.ShiftRepository,
            _scenario.MemberRepository,
            _notificationRepository,
            new NotificationService(_notificationRepository, timeProvider, NullLogger<NotificationService>.Instance),
            timeProvider);

        return new CoverageService(
            expiry,
            new EventLifecycle(_scenario.EventRepository, timeProvider),
            _scenario.ShiftRepository,
            alerts);
    }
}
