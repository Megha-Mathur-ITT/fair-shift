using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Rules;

public class RuleEngineTests
{
    private const int RahulId = 11;
    private const int HoursPerDay = 24;
    private static readonly DateTime TechFestDayOne = new(2027, 1, 12);
    private static readonly AssignmentRuleSettings DefaultSettings = new(MaxHoursPerDay: 8, MinRestGapMinutes: 30);
    private static readonly Skill FirstAid = new() { Id = 1, Name = "First Aid", Code = "FIRST_AID", IsActive = true };
    private static readonly Skill Registration = new() { Id = 2, Name = "Registration", Code = "REGISTRATION", IsActive = true };

    private readonly RuleEngine _ruleEngine = AssignmentRules.CreateEngine();

    [Fact]
    public void EligibleVolunteer_PassesEveryRule()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);

        var failures = FindFailures(registrationDesk, Rahul());

        Assert.Empty(failures);
    }

    [Fact]
    public void S30_OverlappingShift_IsRejectedWithTheShiftAlreadyHeld()
    {
        var registrationDesk = ShiftAt("Registration", 9, 13, Registration);
        var soundCheck = ShiftAt("Sound Check", 10, 14);

        var failure = Assert.Single(FindFailures(soundCheck, Rahul(), heldShifts: [registrationDesk]));

        Assert.Equal(RuleCodes.NoOverlap, failure.RuleCode);
        Assert.Equal("Already on Registration until 13:00 (12 Jan).", failure.Reason);
    }

    [Fact]
    public void S31_ExceedingTheDailyLimit_ShowsHoursSoFarAndTheLimit()
    {
        var morning = ShiftAt("Gate Crowd Control", 8, 12);
        var afternoon = ShiftAt("Registration Desk PM", 13, 16, Registration);
        var evening = ShiftAt("Evening Crowd", 16.5, 19);

        var failure = Assert.Single(FindFailures(evening, Rahul(), heldShifts: [morning, afternoon]));

        Assert.Equal(RuleCodes.MaxHoursPerDay, failure.RuleCode);
        Assert.Contains("Would work 9.5 hours", failure.Reason);
        Assert.Contains("7 hours already assigned", failure.Reason);
        Assert.Contains("daily limit is 8 hours", failure.Reason);
    }

    [Fact]
    public void S31_ReachingExactlyTheDailyLimit_IsAllowed()
    {
        var morning = ShiftAt("Registration Desk AM", 9, 13, Registration);
        var afternoon = ShiftAt("Sound Check", 13.5, 17.5);

        Assert.Empty(FindFailures(afternoon, Rahul(), heldShifts: [morning]));
    }

    [Fact]
    public void S31_HoursOnOtherDays_DoNotCount()
    {
        var previousDaySetup = ShiftAt("Setup", 9 - HoursPerDay, 17 - HoursPerDay);
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);

        Assert.Empty(FindFailures(registrationDesk, Rahul(), heldShifts: [previousDaySetup]));
    }

    [Fact]
    public void S32_ShiftStartingInsideTheRestGap_ShowsTheRemainingBreak()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);
        var soundCheck = ShiftAt("Sound Check", 13.25, 15);

        var failure = Assert.Single(FindFailures(soundCheck, Rahul(), heldShifts: [registrationDesk]));

        Assert.Equal(RuleCodes.MinRestGap, failure.RuleCode);
        Assert.Equal(
            "Only 15 minutes of rest next to Registration Desk AM; the minimum break is 30 minutes, "
            + "so 15 more minutes are needed.",
            failure.Reason);
    }

    [Fact]
    public void S32_RestGapIsCheckedBeforeTheNextShiftToo()
    {
        var registrationDeskPm = ShiftAt("Registration Desk PM", 13, 17, Registration);
        var soundCheck = ShiftAt("Sound Check", 10, 13);

        var failure = Assert.Single(FindFailures(soundCheck, Rahul(), heldShifts: [registrationDeskPm]));

        Assert.Equal(RuleCodes.MinRestGap, failure.RuleCode);
    }

    [Fact]
    public void S33_MissingRequiredSkill_IsRejected()
    {
        var firstAidDesk = ShiftAt("First-aid Desk", 9, 13, FirstAid);

        var failure = Assert.Single(FindFailures(firstAidDesk, Rahul()));

        Assert.Equal(RuleCodes.RequiredSkill, failure.RuleCode);
        Assert.Equal("Does not have the required skill First Aid.", failure.Reason);
    }

    [Fact]
    public void S33_ShiftWithoutRequiredSkill_AcceptsAnyVolunteer()
    {
        var soundCheck = ShiftAt("Sound Check", 10, 14);
        var rahul = Rahul();
        rahul.UserSkills.Clear();

        Assert.Empty(FindFailures(soundCheck, rahul));
    }

    [Fact]
    public void S34_FullShift_IsRejected()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration, headcount: 2);
        HoldPlace(registrationDesk, volunteerId: 13, AssignmentStatus.Confirmed);
        HoldPlace(registrationDesk, volunteerId: 14, AssignmentStatus.Pending);

        var failure = Assert.Single(FindFailures(registrationDesk, Rahul()));

        Assert.Equal(RuleCodes.ShiftCapacity, failure.RuleCode);
        Assert.Equal("The shift is full: 2 of 2 places are taken.", failure.Reason);
    }

    [Theory]
    [InlineData(AssignmentStatus.Declined)]
    [InlineData(AssignmentStatus.Expired)]
    [InlineData(AssignmentStatus.Removed)]
    public void S34_ReleasedPlaces_AreFreeAgain(AssignmentStatus releasedStatus)
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration, headcount: 1);
        HoldPlace(registrationDesk, volunteerId: 13, releasedStatus);

        Assert.Empty(FindFailures(registrationDesk, Rahul()));
    }

    [Theory]
    [InlineData(7, 11)]
    [InlineData(10, 15)]
    public void S35_ShiftOutsideAvailability_IsRejected(int startHour, int endHour)
    {
        var registrationDesk = ShiftAt("Registration Desk AM", startHour, endHour, Registration);

        var failure = Assert.Single(FindFailures(registrationDesk, Rahul(availableFrom: 8, availableUntil: 14)));

        Assert.Equal(RuleCodes.Availability, failure.RuleCode);
        Assert.Contains("outside the stated availability", failure.Reason);
    }

    [Fact]
    public void S35_AvailabilityOnAnotherWeekday_DoesNotMatch()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);
        var rahul = Rahul();
        rahul.AvailabilityWindows.Single().DayOfWeek = TechFestDayOne.AddDays(1).DayOfWeek;

        var failure = Assert.Single(FindFailures(registrationDesk, rahul));

        Assert.Equal(RuleCodes.Availability, failure.RuleCode);
    }

    [Fact]
    public void S35_VolunteerWithoutAvailability_IsNeverMatched()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);
        var rahul = Rahul();
        rahul.AvailabilityWindows.Clear();

        var failure = Assert.Single(FindFailures(registrationDesk, rahul));

        Assert.Equal(RuleCodes.Availability, failure.RuleCode);
    }

    [Fact]
    public void S36_SeveralBrokenRules_AreAllReturnedTogether()
    {
        var registrationDesk = ShiftAt("Registration Desk AM", 9, 13, Registration);
        var firstAidDesk = ShiftAt("First-aid Desk", 12, 18, FirstAid, headcount: 1);
        HoldPlace(firstAidDesk, volunteerId: 13, AssignmentStatus.Confirmed);

        var failures = FindFailures(
            firstAidDesk,
            Rahul(availableFrom: 8, availableUntil: 14),
            heldShifts: [registrationDesk]);

        Assert.Equal(
            [
                RuleCodes.NoOverlap,
                RuleCodes.MaxHoursPerDay,
                RuleCodes.RequiredSkill,
                RuleCodes.ShiftCapacity,
                RuleCodes.Availability
            ],
            failures.Select(failure => failure.RuleCode));
    }

    private IReadOnlyList<RuleFailure> FindFailures(Shift shift, User volunteer, IReadOnlyList<Shift>? heldShifts = null)
    {
        return _ruleEngine.FindAllFailures(new ProposedAssignment(shift, volunteer, heldShifts ?? [], DefaultSettings));
    }

    private static Shift ShiftAt(string title, double startHour, double endHour, Skill? skill = null, int headcount = 3)
    {
        return new Shift
        {
            EventId = 1,
            Title = title,
            StartTime = TechFestDayOne.AddHours(startHour),
            EndTime = TechFestDayOne.AddHours(endHour),
            RequiredSkillId = skill?.Id,
            RequiredSkill = skill,
            Headcount = headcount
        };
    }

    private static void HoldPlace(Shift shift, int volunteerId, AssignmentStatus status)
    {
        shift.Assignments.Add(new Assignment { ShiftId = shift.Id, VolunteerId = volunteerId, Status = status });
    }

    private static User Rahul(int availableFrom = 8, int availableUntil = 20)
    {
        var rahul = new User { Id = RahulId, Name = "Rahul Sharma" };
        rahul.UserSkills.Add(new UserSkill { UserId = RahulId, SkillId = Registration.Id, Skill = Registration });
        rahul.AvailabilityWindows.Add(new AvailabilityWindow
        {
            UserId = RahulId,
            DayOfWeek = TechFestDayOne.DayOfWeek,
            StartTime = new TimeOnly(availableFrom, 0),
            EndTime = new TimeOnly(availableUntil, 0)
        });
        return rahul;
    }
}
