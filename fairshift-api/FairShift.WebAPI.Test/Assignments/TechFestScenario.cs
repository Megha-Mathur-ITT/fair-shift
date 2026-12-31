using System.Globalization;
using FairShift.WebAPI.Repository.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Assignments;

internal class TechFestScenario
{
    public static readonly DateTime DayOne = new(2027, 1, 12);
    public static readonly Skill FirstAid = new() { Id = 1, Name = "First Aid", Code = "FIRST_AID", IsActive = true };
    public static readonly Skill Registration = new() { Id = 2, Name = "Registration", Code = "REGISTRATION", IsActive = true };

    public TechFestScenario()
    {
        EventRepository.SavedEvents.Add(TechFest);
        ShiftRepository = new InMemoryShiftRepository(EventRepository);
        AssignmentRepository = new InMemoryAssignmentRepository(ShiftRepository);
    }

    public Event TechFest { get; } = DemoEvents.TechFest();
    public InMemoryEventRepository EventRepository { get; } = new();
    public InMemoryShiftRepository ShiftRepository { get; }
    public InMemoryAssignmentRepository AssignmentRepository { get; }
    public InMemoryUserRepository UserRepository { get; } = new();
    public InMemoryEventMemberRepository MemberRepository { get; } = new();
    public InMemoryRuleSettingRepository RuleSettingRepository { get; } = new();

    public Shift AddShift(int id, string title, int startHour, int endHour, Skill? skill = null, int headcount = 2)
    {
        var shift = new Shift
        {
            Id = id,
            EventId = TechFest.Id,
            Event = TechFest,
            Title = title,
            StartTime = DayOne.AddHours(startHour),
            EndTime = DayOne.AddHours(endHour),
            RequiredSkillId = skill?.Id,
            RequiredSkill = skill,
            Headcount = headcount
        };
        ShiftRepository.SavedShifts.Add(shift);
        return shift;
    }

    public User AddVolunteer(int id, string name, Skill skill)
    {
        var volunteer = new User { Id = id, Name = name, AccountStatus = AccountStatus.Active };
        volunteer.UserSkills.Add(new UserSkill { UserId = id, SkillId = skill.Id, Skill = skill });
        volunteer.AvailabilityWindows.Add(new AvailabilityWindow
        {
            UserId = id,
            DayOfWeek = DayOne.DayOfWeek,
            StartTime = new TimeOnly(8, 0),
            EndTime = new TimeOnly(18, 0)
        });
        var membership = new EventMember
        {
            EventId = TechFest.Id,
            Event = TechFest,
            UserId = id,
            User = volunteer,
            Role = EventRole.Volunteer
        };
        volunteer.EventMemberships.Add(membership);
        MemberRepository.SavedMembers.Add(membership);
        UserRepository.SavedUsers.Add(volunteer);
        return volunteer;
    }

    public Assignment Hold(Shift shift, User volunteer, AssignmentStatus status = AssignmentStatus.Confirmed)
    {
        var assignment = new Assignment
        {
            Id = 100 + shift.Assignments.Count,
            ShiftId = shift.Id,
            Shift = shift,
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Status = status
        };
        shift.Assignments.Add(assignment);
        return assignment;
    }

    public void SetAcceptWithinHours(int hours)
    {
        RuleSettingRepository.SavedSettings.Add(new RuleSetting
        {
            Key = RuleSettingKeys.AcceptWithinHours,
            Value = hours.ToString(CultureInfo.InvariantCulture)
        });
    }

    public RuleSettingsService RuleSettingsService(TimeProvider timeProvider) =>
        new(RuleSettingRepository, timeProvider);

    public ProposedAssignmentBuilder ProposedAssignmentBuilder(TimeProvider timeProvider) =>
        new(UserRepository, AssignmentRepository, RuleSettingsService(timeProvider));
}
