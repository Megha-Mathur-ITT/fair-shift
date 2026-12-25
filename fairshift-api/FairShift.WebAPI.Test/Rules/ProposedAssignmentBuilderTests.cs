using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Rules;

public class ProposedAssignmentBuilderTests
{
    private const int AnitaId = 1;
    private const int RahulId = 11;
    private static readonly DateTime TechFestDayOne = new(2027, 1, 12);

    private readonly InMemoryEventRepository _eventRepository = new();
    private readonly InMemoryShiftRepository _shiftRepository;
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly RuleSettingsService _ruleSettingsService;
    private readonly ProposedAssignmentBuilder _builder;
    private readonly RuleEngine _ruleEngine = AssignmentRules.CreateEngine();
    private readonly User _rahul;

    public ProposedAssignmentBuilderTests()
    {
        _eventRepository.SavedEvents.Add(DemoEvents.TechFest());
        _shiftRepository = new InMemoryShiftRepository(_eventRepository);
        _ruleSettingsService = new RuleSettingsService(new InMemoryRuleSettingRepository(), new FixedTimeProvider());
        _builder = new ProposedAssignmentBuilder(
            _userRepository,
            new InMemoryAssignmentRepository(_shiftRepository),
            _ruleSettingsService);
        _rahul = AvailableAllDay(new User { Id = RahulId, Name = "Rahul Sharma" });
        _userRepository.SavedUsers.Add(_rahul);
    }

    [Fact]
    public async Task S13_RaisedDailyLimit_AppliesToTheNextCheck()
    {
        SavedShiftHeldByRahul(1, "Registration Desk AM", 9, 13);
        var longAfternoon = SavedShift(2, "Logistics Runner", 13.5, 19.5);
        Assert.Equal([RuleCodes.MaxHoursPerDay], await FailedRuleCodesAsync(longAfternoon));

        await _ruleSettingsService.UpdateRuleSettingsAsync(Settings(maxHoursPerDay: 10, minRestGapMinutes: 30), AnitaId);

        Assert.Empty(await FailedRuleCodesAsync(longAfternoon));
    }

    [Fact]
    public async Task S14_LongerRestGap_AppliesToTheNextCheck()
    {
        SavedShiftHeldByRahul(1, "Registration Desk AM", 9, 13);
        var soundCheck = SavedShift(2, "Sound Check", 13.5, 16);
        Assert.Empty(await FailedRuleCodesAsync(soundCheck));

        await _ruleSettingsService.UpdateRuleSettingsAsync(Settings(maxHoursPerDay: 8, minRestGapMinutes: 45), AnitaId);

        Assert.Equal([RuleCodes.MinRestGap], await FailedRuleCodesAsync(soundCheck));
    }

    [Fact]
    public async Task ShiftBeingChecked_IsNotCountedAsAlreadyHeld()
    {
        var registrationDesk = SavedShiftHeldByRahul(1, "Registration Desk AM", 9, 13);

        var proposal = Assert.Single(await _builder.BuildForVolunteerAsync(RahulId, [registrationDesk]));

        Assert.Empty(proposal.OtherHeldShifts);
    }

    [Fact]
    public async Task CancelledShifts_AreNotCountedAsHeld()
    {
        SavedShiftHeldByRahul(1, "Registration Desk AM", 9, 13).IsCancelled = true;
        var soundCheck = SavedShift(2, "Sound Check", 10, 14);

        var proposal = Assert.Single(await _builder.BuildForVolunteerAsync(RahulId, [soundCheck]));

        Assert.Empty(proposal.OtherHeldShifts);
    }

    [Fact]
    public async Task UnknownVolunteer_IsReportedAsNotFound()
    {
        var soundCheck = SavedShift(1, "Sound Check", 10, 14);

        await Assert.ThrowsAsync<NotFoundException>(() => _builder.BuildForVolunteerAsync(99, [soundCheck]));
    }

    private async Task<IEnumerable<string>> FailedRuleCodesAsync(Shift shift)
    {
        var proposal = Assert.Single(await _builder.BuildForVolunteerAsync(RahulId, [shift]));
        return _ruleEngine.FindAllFailures(proposal).Select(failure => failure.RuleCode);
    }

    private Shift SavedShiftHeldByRahul(int id, string title, double startHour, double endHour)
    {
        var shift = SavedShift(id, title, startHour, endHour);
        shift.Assignments.Add(new Assignment
        {
            ShiftId = id,
            Shift = shift,
            VolunteerId = RahulId,
            Volunteer = _rahul,
            Status = AssignmentStatus.Confirmed
        });
        return shift;
    }

    private Shift SavedShift(int id, string title, double startHour, double endHour)
    {
        var shift = new Shift
        {
            Id = id,
            EventId = 1,
            Event = _eventRepository.SavedEvents.Single(),
            Title = title,
            StartTime = TechFestDayOne.AddHours(startHour),
            EndTime = TechFestDayOne.AddHours(endHour),
            Headcount = 2
        };
        _shiftRepository.SavedShifts.Add(shift);
        return shift;
    }

    private static User AvailableAllDay(User volunteer)
    {
        volunteer.AvailabilityWindows.Add(new AvailabilityWindow
        {
            UserId = volunteer.Id,
            DayOfWeek = TechFestDayOne.DayOfWeek,
            StartTime = new TimeOnly(6, 0),
            EndTime = new TimeOnly(22, 0)
        });
        return volunteer;
    }

    private static UpdateRuleSettingsRequest Settings(int maxHoursPerDay, int minRestGapMinutes) => new()
    {
        MaxHoursPerDay = maxHoursPerDay,
        MinRestGapMinutes = minRestGapMinutes,
        ReminderLeadHours = 24,
        AcceptWithinHours = 24
    };
}
