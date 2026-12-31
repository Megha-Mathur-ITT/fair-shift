using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Service.Services.Shifts;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Shifts;

public class ShiftServiceTests
{
    private const int TechFestId = 1;
    private const int ClosedMeetupId = 3;
    private const int FirstAidSkillId = 1;
    private const int RegistrationSkillId = 2;
    private const int RetiredSkillId = 3;

    private static readonly DateTime TechFestDayOne = new(2027, 1, 12);

    private readonly InMemoryEventRepository _eventRepository = new();
    private readonly InMemoryShiftRepository _shiftRepository;
    private readonly InMemorySkillRepository _skillRepository = new();
    private readonly InMemoryUserRepository _userRepository = new();

    public ShiftServiceTests()
    {
        _eventRepository.SavedEvents.AddRange([DemoEvents.TechFest(), DemoEvents.ClosedMeetup()]);
        _shiftRepository = new InMemoryShiftRepository(_eventRepository);
        _skillRepository.SavedSkills.AddRange([
            new Skill { Id = FirstAidSkillId, Name = "First Aid", Code = "FIRST_AID", IsActive = true },
            new Skill { Id = RegistrationSkillId, Name = "Registration", Code = "REGISTRATION", IsActive = true },
            new Skill { Id = RetiredSkillId, Name = "Ushering", Code = "USHERING", IsActive = false }
        ]);
    }

    [Fact]
    public async Task S18_ShiftWithTimeSkillAndHeadcount_IsSavedAndListedAsOpen()
    {
        var service = ServiceAt(FixedTimeProvider.DefaultNow);
        await service.CreateShiftAsync(TechFestId, ValidRequest());

        var shift = Assert.Single(await service.GetShiftsAsync(TechFestId));

        Assert.Equal("First-aid Desk", shift.Title);
        Assert.Equal("First Aid", shift.RequiredSkillName);
        Assert.Equal(2, shift.Headcount);
        Assert.Equal(0, shift.ConfirmedCount + shift.PendingCount);
        Assert.False(shift.IsCancelled);
    }

    [Fact]
    public async Task S18_ShiftWithoutRequiredSkill_IsAllowed()
    {
        var request = ValidRequest();
        request.RequiredSkillId = null;

        var shift = await ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request);

        Assert.Null(shift.RequiredSkillName);
    }

    [Theory]
    [InlineData("2027-01-11 09:00", "2027-01-11 13:00")]
    [InlineData("2027-01-14 20:00", "2027-01-15 02:00")]
    public async Task S19_ShiftOutsideEventDates_IsRejected(string start, string end)
    {
        var request = ValidRequest();
        request.StartTime = DateTime.Parse(start);
        request.EndTime = DateTime.Parse(end);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request));

        Assert.Equal(ErrorCodes.ShiftOutsideEventDates, exception.ErrorCode);
    }

    [Fact]
    public async Task S19_ShiftEndingAtMidnightAfterLastDay_IsAccepted()
    {
        var request = ValidRequest();
        request.StartTime = new DateTime(2027, 1, 14, 20, 0, 0);
        request.EndTime = new DateTime(2027, 1, 15, 0, 0, 0);

        var shift = await ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request);

        Assert.Equal(request.EndTime, shift.EndTime);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public async Task S20_EndTimeNotAfterStartTime_IsRejected(int durationHours)
    {
        var request = ValidRequest();
        request.EndTime = request.StartTime!.Value.AddHours(durationHours);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request));

        Assert.Equal(ErrorCodes.ShiftTimeInvalid, exception.ErrorCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task S20_HeadcountBelowOne_IsRejected(int headcount)
    {
        var request = ValidRequest();
        request.Headcount = headcount;

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request));

        Assert.Equal(ErrorCodes.ShiftHeadcountInvalid, exception.ErrorCode);
    }

    [Fact]
    public async Task S21_MovingStaffedShiftOntoAnotherAssignment_FlagsOverlapAndKeepsVolunteer()
    {
        var priya = Volunteer(13, "Priya Nair", FirstAidSkillId);
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        var hospitality = SavedShift(2, "Hospitality Desk", 14, 16, skillId: null);
        Assign(priya, firstAid);
        Assign(priya, hospitality);
        var request = RequestFor(firstAid);
        request.EndTime = TechFestDayOne.AddHours(15);

        var response = await ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, request);

        var conflict = Assert.Single(response.AssignmentConflicts);
        Assert.Contains("Priya Nair", conflict);
        Assert.Contains("Hospitality Desk", conflict);
        Assert.Equal(AssignmentStatus.Confirmed, firstAid.Assignments.Single().Status);
    }

    [Fact]
    public async Task S21_LoweringHeadcountBelowAssignedVolunteers_IsFlagged()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);
        Assign(Volunteer(14, "Vol One", FirstAidSkillId), firstAid);
        var request = RequestFor(firstAid);
        request.Headcount = 1;

        var response = await ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, request);

        var conflict = Assert.Single(response.AssignmentConflicts);
        Assert.Equal(string.Format(ResponseMessages.ConflictOverCapacity, 2, 1), conflict);
    }

    [Fact]
    public async Task S21_ChangingRequiredSkill_FlagsVolunteersWithoutIt()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);
        var request = RequestFor(firstAid);
        request.RequiredSkillId = RegistrationSkillId;

        var response = await ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, request);

        var missingSkill = string.Format(ResponseMessages.RuleMissingSkill, "Registration");
        Assert.Equal(
            [string.Format(ResponseMessages.ConflictForVolunteer, "Priya Nair", missingSkill)],
            response.AssignmentConflicts);
    }

    [Fact]
    public async Task S21_MovingShiftOutsideVolunteerAvailability_IsFlagged()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);
        var request = RequestFor(firstAid);
        request.StartTime = TechFestDayOne.AddHours(19);
        request.EndTime = TechFestDayOne.AddHours(22);

        var response = await ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, request);

        var conflict = Assert.Single(response.AssignmentConflicts);
        Assert.StartsWith("Priya Nair: The shift", conflict);
        Assert.Contains("outside the stated availability", conflict);
    }

    [Fact]
    public async Task S21_ChangeWithoutConflicts_ReportsNone()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);
        var request = RequestFor(firstAid);
        request.StartTime = TechFestDayOne.AddHours(10);

        var response = await ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, request);

        Assert.Empty(response.AssignmentConflicts);
        Assert.Equal(TechFestDayOne.AddHours(10), response.Shift.StartTime);
    }

    [Fact]
    public async Task S22_ClosedEvent_RejectsNewShifts()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(ClosedMeetupId, ValidRequest()));

        Assert.Equal(ErrorCodes.EventClosed, exception.ErrorCode);
    }

    [Fact]
    public async Task RetiredSkill_CannotBeChosenForANewShift()
    {
        var request = ValidRequest();
        request.RequiredSkillId = RetiredSkillId;

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).CreateShiftAsync(TechFestId, request));

        Assert.Equal(ErrorCodes.SkillRetired, exception.ErrorCode);
    }

    [Fact]
    public async Task CancellingShift_ReleasesItsAssignments()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);

        await ServiceAt(FixedTimeProvider.DefaultNow).CancelShiftAsync(firstAid.Id);

        Assert.True(firstAid.IsCancelled);
        Assert.Equal(AssignmentStatus.Removed, firstAid.Assignments.Single().Status);
    }

    [Fact]
    public async Task CancellingShiftThatHasStarted_IsRejected()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        var duringTheShift = new DateTimeOffset(TechFestDayOne.AddHours(10), TimeSpan.Zero);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => ServiceAt(duringTheShift).CancelShiftAsync(firstAid.Id));

        Assert.Equal(ErrorCodes.ShiftAlreadyStarted, exception.ErrorCode);
    }

    [Fact]
    public async Task CancelledShift_CannotBeEdited()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        firstAid.IsCancelled = true;

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => ServiceAt(FixedTimeProvider.DefaultNow).UpdateShiftAsync(firstAid.Id, RequestFor(firstAid)));

        Assert.Equal(ErrorCodes.ShiftCancelled, exception.ErrorCode);
    }

    [Fact]
    public async Task ShiftDetail_ListsOnlyVolunteersHoldingAPlace()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        Assign(Volunteer(13, "Priya Nair", FirstAidSkillId), firstAid);
        Assign(Volunteer(11, "Rahul Sharma", RegistrationSkillId), firstAid);
        firstAid.Assignments.Last().Status = AssignmentStatus.Removed;

        var detail = await ServiceAt(FixedTimeProvider.DefaultNow).GetShiftAsync(firstAid.Id);

        Assert.Equal("Tech Fest 2027", detail.EventTitle);
        Assert.Equal("Priya Nair", Assert.Single(detail.Assignments).VolunteerName);
        Assert.True(detail.AcceptsVolunteerChanges);
    }

    [Fact]
    public async Task ShiftDetail_OfAStartedShift_NoLongerAcceptsVolunteerChanges()
    {
        var firstAid = SavedShift(1, "First-aid Desk", 9, 13, FirstAidSkillId);
        var duringTheShift = new DateTimeOffset(TechFestDayOne.AddHours(10), TimeSpan.Zero);

        var detail = await ServiceAt(duringTheShift).GetShiftAsync(firstAid.Id);

        Assert.False(detail.AcceptsVolunteerChanges);
    }

    private ShiftService ServiceAt(DateTimeOffset now)
    {
        var timeProvider = new FixedTimeProvider(now);
        var assignmentRepository = new InMemoryAssignmentRepository(_shiftRepository);
        var proposedAssignmentBuilder = new ProposedAssignmentBuilder(
            _userRepository,
            assignmentRepository,
            new RuleSettingsService(new InMemoryRuleSettingRepository(), timeProvider));
        var eventLifecycle = new EventLifecycle(_eventRepository, timeProvider);
        return new ShiftService(
            _shiftRepository,
            _skillRepository,
            eventLifecycle,
            new ChangeableShiftFinder(_shiftRepository, eventLifecycle),
            new AssignmentConflictFinder(assignmentRepository, proposedAssignmentBuilder, AssignmentRules.CreateEngine()),
            TestAssignmentExpiry.Create(assignmentRepository, new InMemoryEventMemberRepository(), timeProvider),
            timeProvider);
    }

    private Shift SavedShift(int id, string title, int startHour, int endHour, int? skillId)
    {
        var shift = new Shift
        {
            Id = id,
            EventId = TechFestId,
            Event = _eventRepository.SavedEvents.Single(evt => evt.Id == TechFestId),
            Title = title,
            StartTime = TechFestDayOne.AddHours(startHour),
            EndTime = TechFestDayOne.AddHours(endHour),
            RequiredSkillId = skillId,
            RequiredSkill = _skillRepository.SavedSkills.SingleOrDefault(skill => skill.Id == skillId),
            Headcount = 2
        };
        _shiftRepository.SavedShifts.Add(shift);
        return shift;
    }

    private User Volunteer(int id, string name, int skillId)
    {
        var volunteer = new User { Id = id, Name = name };
        volunteer.UserSkills.Add(new UserSkill { UserId = id, SkillId = skillId });
        volunteer.AvailabilityWindows.Add(new AvailabilityWindow
        {
            UserId = id,
            DayOfWeek = TechFestDayOne.DayOfWeek,
            StartTime = new TimeOnly(8, 0),
            EndTime = new TimeOnly(18, 0)
        });
        _userRepository.SavedUsers.Add(volunteer);
        return volunteer;
    }

    private static void Assign(User volunteer, Shift shift)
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

    private static SaveShiftRequest RequestFor(Shift shift) => new()
    {
        Title = shift.Title,
        StartTime = shift.StartTime,
        EndTime = shift.EndTime,
        RequiredSkillId = shift.RequiredSkillId,
        Headcount = shift.Headcount
    };

    private static SaveShiftRequest ValidRequest() => new()
    {
        Title = "First-aid Desk",
        StartTime = TechFestDayOne.AddHours(9),
        EndTime = TechFestDayOne.AddHours(18),
        RequiredSkillId = FirstAidSkillId,
        Headcount = 2
    };
}
