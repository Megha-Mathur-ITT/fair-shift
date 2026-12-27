using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.Strategies;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Assignments;

public class AutoAssignServiceTests
{
    private const int KaranId = 10;
    private const int RahulId = 11;
    private const int PriyaId = 13;
    private const int AnuId = 21;

    private readonly TechFestScenario _scenario = new();
    private readonly InMemoryNotificationRepository _notificationRepository = new();
    private readonly InMemoryAuditLogRepository _auditLogRepository = new();

    [Fact]
    public async Task S26_LeastLoaded_AssignsTheVolunteerWithFewerHoursFirst()
    {
        var morningDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        var afternoonDesk = _scenario.AddShift(2, "Registration Desk PM", 14, 18, Registration, headcount: 1);
        var priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", Registration);
        _scenario.AddVolunteer(AnuId, "Anu Shah", Registration);
        _scenario.Hold(morningDesk, priya);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(1, result.Assigned);
        Assert.Equal(AnuId, Assert.Single(afternoonDesk.Assignments).VolunteerId);
        Assert.Equal(AssignmentStatus.Pending, afternoonDesk.Assignments.Single().Status);
        Assert.Empty(result.Unfilled);
    }

    [Fact]
    public async Task S26_AutoAssign_OnlyCreatesAssignmentsThatPassTheRules()
    {
        var firstAidDesk = _scenario.AddShift(1, "First-aid Desk", 9, 13, FirstAid, headcount: 2);
        _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(1, result.Assigned);
        Assert.Equal(PriyaId, Assert.Single(firstAidDesk.Assignments).VolunteerId);
        Assert.True(result.Rejected >= 1);
        Assert.Contains(result.Failures, failure => failure.VolunteerId == RahulId);
    }

    [Fact]
    public async Task S29_WhenNobodyQualifies_TheShiftStaysUnfilled()
    {
        var firstAidDesk = _scenario.AddShift(1, "First-aid Desk", 9, 13, FirstAid, headcount: 1);
        _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(0, result.Assigned);
        Assert.Empty(firstAidDesk.Assignments);
        var unfilled = Assert.Single(result.Unfilled);
        Assert.Equal("First-aid Desk", unfilled.Title);
        Assert.Equal(1, unfilled.OpenPlaces);
        Assert.Equal(1, result.UnfilledShifts);
    }

    [Fact]
    public async Task S27_SkillPriority_AssignsTheVolunteerWithTheRequiredSkillFirst()
    {
        _scenario.TechFest.MatchingStrategy = MatchingStrategyType.SkillPriority;
        var morningDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        var firstAidDesk = _scenario.AddShift(2, "First-aid Desk", 14, 18, FirstAid, headcount: 1);
        var priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);
        _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _scenario.Hold(morningDesk, priya);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(PriyaId, Assert.Single(firstAidDesk.Assignments).VolunteerId);
        Assert.Equal(0, result.Rejected);
        Assert.DoesNotContain(result.Failures, failure => failure.VolunteerId == RahulId);
    }

    [Fact]
    public async Task S28_FairnessBalanced_AssignsTheVolunteerWithFewerEventHours()
    {
        _scenario.TechFest.MatchingStrategy = MatchingStrategyType.FairnessBalanced;
        var morningDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        var afternoonDesk = _scenario.AddShift(2, "Registration Desk PM", 14, 18, Registration, headcount: 1);
        var priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", Registration);
        _scenario.AddVolunteer(AnuId, "Anu Shah", Registration);
        _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _scenario.Hold(morningDesk, priya);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(1, result.Assigned);
        Assert.Equal(0, result.UnfilledShifts);
        Assert.Empty(result.Unfilled);
        Assert.Equal(AnuId, Assert.Single(afternoonDesk.Assignments).VolunteerId);
    }

    [Theory]
    [InlineData(MatchingStrategyType.LeastLoaded)]
    [InlineData(MatchingStrategyType.SkillPriority)]
    [InlineData(MatchingStrategyType.FairnessBalanced)]
    public async Task AutoAssign_FillsOpenPlacesForEveryMatchingStrategy(MatchingStrategyType strategy)
    {
        _scenario.TechFest.MatchingStrategy = strategy;
        var desk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        _scenario.AddVolunteer(AnuId, "Anu Shah", Registration);

        var result = await Service().AutoAssignAsync(_scenario.TechFest.Id, KaranId);

        Assert.Equal(1, result.Assigned);
        Assert.Equal(AnuId, Assert.Single(desk.Assignments).VolunteerId);
        Assert.Empty(result.Unfilled);
    }

    private AutoAssignService Service()
    {
        var timeProvider = new FixedTimeProvider();
        var notificationService = new NotificationService(
            _notificationRepository, timeProvider, NullLogger<NotificationService>.Instance);
        var notifier = new AssignmentNotifier(notificationService, _scenario.MemberRepository, timeProvider);
        var expiry = new PendingAssignmentExpiry(_scenario.AssignmentRepository, notifier, timeProvider);
        var writer = new PendingAssignmentWriter(
            _scenario.AssignmentRepository,
            _scenario.RuleSettingsService(timeProvider),
            notifier,
            new AuditTrail(_auditLogRepository, timeProvider),
            timeProvider);

        return new AutoAssignService(
            expiry,
            new EventLifecycle(_scenario.EventRepository, timeProvider),
            new MatchingStrategyFactory(
            [
                new LeastLoadedStrategy(),
                new SkillPriorityStrategy(),
                new FairnessBalancedStrategy()
            ]),
            _scenario.ShiftRepository,
            _scenario.UserRepository,
            _scenario.AssignmentRepository,
            _scenario.ProposedAssignmentBuilder(timeProvider),
            AssignmentRules.CreateEngine(),
            writer,
            timeProvider);
    }
}
