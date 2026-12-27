using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Reporting;
using FairShift.WebAPI.Test.Assignments;
using FairShift.WebAPI.Test.Fakes;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Reporting;

public class HoursReportServiceTests
{
    private const int RahulId = 11;
    private const int PriyaId = 13;
    private const int AnuId = 21;

    private readonly TechFestScenario _scenario = new();

    [Fact]
    public async Task S47_HoursReport_ShowsHoursPerVolunteerIncludingUnusedVolunteers()
    {
        var morning = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var firstAid = _scenario.AddShift(2, "First-aid Desk", 14, 18, FirstAid);
        var rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        var priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);
        _scenario.AddVolunteer(AnuId, "Anu Shah", Registration);
        _scenario.Hold(morning, rahul);
        _scenario.Hold(firstAid, priya);
        _scenario.Hold(morning, priya, AssignmentStatus.Pending);

        var report = await Service().GetHoursAsync(_scenario.TechFest.Id);

        Assert.Equal("Tech Fest 2027", report.EventTitle);
        Assert.Equal(12, report.TotalHours);
        Assert.Equal(["Priya Nair", "Rahul Sharma", "Anu Shah"], report.Volunteers.Select(row => row.VolunteerName));

        var priyaHours = report.Volunteers.Single(row => row.VolunteerId == PriyaId);
        Assert.Equal(4, priyaHours.ConfirmedHours);
        Assert.Equal(4, priyaHours.PendingHours);
        Assert.Equal(8, priyaHours.TotalHours);

        var rahulHours = report.Volunteers.Single(row => row.VolunteerId == RahulId);
        Assert.Equal(4, rahulHours.ConfirmedHours);
        Assert.Equal(0, rahulHours.PendingHours);

        var anuHours = report.Volunteers.Single(row => row.VolunteerId == AnuId);
        Assert.Equal(0, anuHours.TotalHours);
    }

    [Fact]
    public async Task S47_CancelledShiftHours_AreNotCounted()
    {
        var cancelled = _scenario.AddShift(1, "Cancelled Desk", 9, 13, Registration);
        cancelled.IsCancelled = true;
        var rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _scenario.Hold(cancelled, rahul);

        var report = await Service().GetHoursAsync(_scenario.TechFest.Id);

        Assert.Equal(0, Assert.Single(report.Volunteers).TotalHours);
    }

    private HoursReportService Service()
    {
        var timeProvider = new FixedTimeProvider();
        return new HoursReportService(
            TestAssignmentExpiry.Create(_scenario.AssignmentRepository, _scenario.MemberRepository, timeProvider),
            new EventLifecycle(_scenario.EventRepository, timeProvider),
            _scenario.ShiftRepository,
            _scenario.UserRepository);
    }
}
