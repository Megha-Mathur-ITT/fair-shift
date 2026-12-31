using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Volunteers;
using FairShift.WebAPI.Test.Assignments;
using FairShift.WebAPI.Test.Fakes;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Volunteers;

public class MyShiftsServiceTests
{
    private const int RahulId = 11;

    private readonly TechFestScenario _scenario = new();
    private readonly User _rahul;

    public MyShiftsServiceTests()
    {
        _rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
    }

    [Fact]
    public async Task S46_MyShifts_ListsUpcomingAssignmentsAndHoursThisWeek()
    {
        var upcoming = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _scenario.Hold(upcoming, _rahul, AssignmentStatus.Pending);
        var thisWeek = ShiftThisWeek();
        _scenario.Hold(thisWeek, _rahul);

        var mine = await Service().GetMyShiftsAsync(RahulId);

        Assert.Equal(4, mine.HoursThisWeek);
        Assert.Contains(mine.Shifts, shift => shift.Title == "Registration Desk AM" && shift.Status == AssignmentStatus.Pending);
        Assert.Contains(mine.Shifts, shift => shift.Title == "Campus Setup");
    }

    [Fact]
    public async Task S54_ExpiredPending_DoesNotAppearOnMyShifts()
    {
        var upcoming = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var overdue = _scenario.Hold(upcoming, _rahul, AssignmentStatus.Pending);
        overdue.ResponseDeadline = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(-1);

        var mine = await Service().GetMyShiftsAsync(RahulId);

        Assert.Empty(mine.Shifts);
        Assert.Equal(AssignmentStatus.Expired, overdue.Status);
    }

    private Shift ShiftThisWeek()
    {
        var shift = _scenario.AddShift(2, "Campus Setup", 9, 13);
        var start = FixedTimeProvider.DefaultNow.UtcDateTime.Date.AddHours(9);
        shift.StartTime = start;
        shift.EndTime = start.AddHours(4);
        return shift;
    }

    private MyShiftsService Service()
    {
        var timeProvider = new FixedTimeProvider();
        var notifications = new InMemoryNotificationRepository();
        return new MyShiftsService(
            TestAssignmentExpiry.Create(_scenario.AssignmentRepository, _scenario.MemberRepository, timeProvider),
            TestShiftReminder.Create(_scenario, notifications, timeProvider),
            _scenario.AssignmentRepository,
            timeProvider);
    }
}
