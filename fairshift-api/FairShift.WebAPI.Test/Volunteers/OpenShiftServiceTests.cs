using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Service.Services.Volunteers;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Volunteers;

public class OpenShiftServiceTests
{
    private const int RahulId = 11;
    private const int PriyaId = 13;
    private static readonly DateTime TechFestDayOne = new(2027, 1, 12);
    private static readonly Skill FirstAid = new() { Id = 1, Name = "First Aid", Code = "FIRST_AID", IsActive = true };
    private static readonly Skill Registration = new() { Id = 2, Name = "Registration", Code = "REGISTRATION", IsActive = true };

    private readonly InMemoryEventRepository _eventRepository = new();
    private readonly InMemoryShiftRepository _shiftRepository;
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly Event _techFest = DemoEvents.TechFest();
    private readonly User _rahul;

    public OpenShiftServiceTests()
    {
        _eventRepository.SavedEvents.Add(_techFest);
        _shiftRepository = new InMemoryShiftRepository(_eventRepository);
        _rahul = TechFestVolunteer(RahulId, "Rahul Sharma", Registration);
    }

    [Fact]
    public async Task S25_OnlyShiftsMatchingSkillsAndAvailability_AreListed()
    {
        SavedShift(1, "Registration Desk AM", 9, 13, Registration);
        SavedShift(2, "First-aid Desk", 9, 13, FirstAid);
        SavedShift(3, "Sound Check", 10, 14);
        SavedShift(4, "Evening Registration", 17, 21, Registration);

        var openShifts = await Service().GetOpenShiftsAsync(RahulId);

        Assert.Equal(["Registration Desk AM", "Sound Check"], openShifts.Select(shift => shift.Title));
    }

    [Fact]
    public async Task S25_OpenShift_ShowsEventAndFreePlaces()
    {
        var registrationDesk = SavedShift(1, "Registration Desk AM", 9, 13, Registration);
        HoldPlace(registrationDesk, TechFestVolunteer(PriyaId, "Priya Nair", Registration));

        var openShift = Assert.Single(await Service().GetOpenShiftsAsync(RahulId));

        Assert.Equal("Tech Fest 2027", openShift.EventTitle);
        Assert.Equal("Registration", openShift.RequiredSkillName);
        Assert.Equal(1, openShift.OpenPlaces);
    }

    [Fact]
    public async Task S25_FullShift_IsNotListed()
    {
        var registrationDesk = SavedShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        HoldPlace(registrationDesk, TechFestVolunteer(PriyaId, "Priya Nair", Registration));

        Assert.Empty(await Service().GetOpenShiftsAsync(RahulId));
    }

    [Fact]
    public async Task ShiftsTheVolunteerAlreadyHolds_AndClashingOnes_AreNotListed()
    {
        var registrationDesk = SavedShift(1, "Registration Desk AM", 9, 13, Registration);
        SavedShift(2, "Sound Check", 10, 14);
        HoldPlace(registrationDesk, _rahul);

        Assert.Empty(await Service().GetOpenShiftsAsync(RahulId));
    }

    [Fact]
    public async Task S23_AddingFirstAidSkill_MakesFirstAidShiftsOpen()
    {
        var priya = TechFestVolunteer(PriyaId, "Priya Nair", Registration);
        SavedShift(1, "First-aid Desk", 9, 13, FirstAid);
        Assert.Empty(await Service().GetOpenShiftsAsync(PriyaId));

        priya.UserSkills.Add(new UserSkill { UserId = PriyaId, SkillId = FirstAid.Id, Skill = FirstAid });

        Assert.Equal("First-aid Desk", Assert.Single(await Service().GetOpenShiftsAsync(PriyaId)).Title);
    }

    [Fact]
    public async Task ShiftsThatHaveStarted_AreNotListed()
    {
        SavedShift(1, "Registration Desk AM", 9, 11, Registration);
        SavedShift(2, "Registration Desk PM", 13, 16, Registration);
        var duringTheMorningShift = new DateTimeOffset(TechFestDayOne.AddHours(10), TimeSpan.Zero);

        var openShifts = await Service(duringTheMorningShift).GetOpenShiftsAsync(RahulId);

        Assert.Equal("Registration Desk PM", Assert.Single(openShifts).Title);
    }

    [Fact]
    public async Task UserWhoVolunteersNowhere_SeesNoOpenShifts()
    {
        SavedShift(1, "Registration Desk AM", 9, 13, Registration);
        _techFest.Members.Clear();

        Assert.Empty(await Service().GetOpenShiftsAsync(RahulId));
    }

    private OpenShiftService Service(DateTimeOffset? now = null)
    {
        var timeProvider = new FixedTimeProvider(now);
        var assignmentRepository = new InMemoryAssignmentRepository(_shiftRepository);
        var builder = new ProposedAssignmentBuilder(
            _userRepository,
            assignmentRepository,
            new RuleSettingsService(new InMemoryRuleSettingRepository(), timeProvider));
        return new OpenShiftService(
            _shiftRepository,
            new EventLifecycle(_eventRepository, timeProvider),
            builder,
            AssignmentRules.CreateEngine(),
            TestAssignmentExpiry.Create(assignmentRepository, new InMemoryEventMemberRepository(), timeProvider),
            timeProvider);
    }

    private Shift SavedShift(int id, string title, int startHour, int endHour, Skill? skill = null, int headcount = 2)
    {
        var shift = new Shift
        {
            Id = id,
            EventId = _techFest.Id,
            Event = _techFest,
            Title = title,
            StartTime = TechFestDayOne.AddHours(startHour),
            EndTime = TechFestDayOne.AddHours(endHour),
            RequiredSkillId = skill?.Id,
            RequiredSkill = skill,
            Headcount = headcount
        };
        _shiftRepository.SavedShifts.Add(shift);
        return shift;
    }

    private static void HoldPlace(Shift shift, User volunteer)
    {
        shift.Assignments.Add(new Assignment
        {
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = AssignmentStatus.Confirmed
        });
    }

    private User TechFestVolunteer(int id, string name, Skill skill)
    {
        var volunteer = new User { Id = id, Name = name };
        volunteer.UserSkills.Add(new UserSkill { UserId = id, SkillId = skill.Id, Skill = skill });
        volunteer.AvailabilityWindows.Add(new AvailabilityWindow
        {
            UserId = id,
            DayOfWeek = TechFestDayOne.DayOfWeek,
            StartTime = new TimeOnly(8, 0),
            EndTime = new TimeOnly(16, 0)
        });
        _techFest.Members.Add(new EventMember { EventId = _techFest.Id, UserId = id, Role = EventRole.Volunteer });
        _userRepository.SavedUsers.Add(volunteer);
        return volunteer;
    }
}
