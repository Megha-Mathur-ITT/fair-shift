using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Events;

public class EventServiceTests
{
    private const int TechFestId = 1;
    private const int ClosedMeetupId = 3;
    private const int FinishedWorkshopId = 4;
    private const int KaranId = 10;

    private readonly InMemoryEventRepository _eventRepository = new();
    private readonly InMemoryShiftRepository _shiftRepository;
    private readonly EventService _eventService;

    public EventServiceTests()
    {
        _eventRepository.SavedEvents.AddRange(
            [DemoEvents.TechFest(), DemoEvents.ClosedMeetup(), DemoEvents.FinishedWorkshop()]);
        _shiftRepository = new InMemoryShiftRepository(_eventRepository);
        var timeProvider = new FixedTimeProvider();

        _eventService = new EventService(
            _eventRepository,
            _shiftRepository,
            new InMemoryUserRepository(),
            new EventLifecycle(_eventRepository, timeProvider),
            timeProvider);
    }

    [Fact]
    public async Task S15_CoordinatorCreatesEvent_ItAppearsOnHisDashboard()
    {
        await _eventService.CreateEventAsync(KaranId, ValidCreateRequest());

        var karansEvents = await _eventService.GetEventsVisibleToUserAsync(KaranId);

        var created = Assert.Single(karansEvents);
        Assert.Equal("Spring Hackathon", created.Title);
        Assert.Equal("Block C", created.Venue);
        Assert.Equal(EventStatus.Scheduled, created.Status);
    }

    [Fact]
    public async Task S15_Creator_BecomesCoordinatorOfTheNewEvent()
    {
        var created = await _eventService.CreateEventAsync(KaranId, ValidCreateRequest());

        var savedEvent = _eventRepository.SavedEvents.Single(evt => evt.Id == created.EventId);
        var membership = Assert.Single(savedEvent.Members);
        Assert.Equal((KaranId, EventRole.Coordinator), (membership.UserId, membership.Role));
        Assert.Equal(KaranId, savedEvent.CreatedByUserId);
    }

    [Fact]
    public async Task S16_EndDateBeforeStartDate_IsRejectedWithMessage()
    {
        var request = ValidCreateRequest();
        request.EndDate = request.StartDate!.Value.AddDays(-1);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _eventService.CreateEventAsync(KaranId, request));

        Assert.Equal(ErrorCodes.EventDatesInvalid, exception.ErrorCode);
        Assert.Equal(ResponseMessages.EventEndsBeforeStart, exception.Message);
    }

    [Fact]
    public async Task EventStartingInThePast_IsRejected()
    {
        var request = ValidCreateRequest();
        request.StartDate = new DateOnly(2026, 12, 1);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _eventService.CreateEventAsync(KaranId, request));

        Assert.Equal(ResponseMessages.EventStartsInPast, exception.Message);
    }

    [Fact]
    public async Task S17_SelectedStrategy_IsStoredWithTheEvent()
    {
        var response = await _eventService.ChangeMatchingStrategyAsync(TechFestId, MatchingStrategyType.FairnessBalanced);

        Assert.Equal(MatchingStrategyType.FairnessBalanced, response.MatchingStrategy);
        Assert.Equal(MatchingStrategyType.FairnessBalanced, TechFest().MatchingStrategy);
    }

    [Fact]
    public async Task S17_StrategyChosenAtCreation_IsStored()
    {
        var request = ValidCreateRequest();
        request.MatchingStrategy = MatchingStrategyType.SkillPriority;

        var created = await _eventService.CreateEventAsync(KaranId, request);

        Assert.Equal(MatchingStrategyType.SkillPriority, created.MatchingStrategy);
    }

    [Fact]
    public async Task S22_ClosingEvent_MakesItReadOnly()
    {
        var closed = await _eventService.CloseEventAsync(TechFestId);

        Assert.Equal(EventStatus.Closed, closed.Status);
        Assert.False(closed.AcceptsChanges);
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _eventService.UpdateEventAsync(TechFestId, ValidUpdateRequest()));
        Assert.Equal(ErrorCodes.EventClosed, exception.ErrorCode);
    }

    [Fact]
    public async Task S22_ClosedEvent_RejectsStrategyChange()
    {
        await Assert.ThrowsAsync<ConflictException>(
            () => _eventService.ChangeMatchingStrategyAsync(ClosedMeetupId, MatchingStrategyType.SkillPriority));
    }

    [Fact]
    public async Task S22_ClosedEvent_RemainsViewable()
    {
        await _eventService.CloseEventAsync(TechFestId);

        var techFest = await _eventService.GetEventAsync(TechFestId);

        Assert.Equal(EventStatus.Closed, techFest.Status);
    }

    [Fact]
    public async Task S22_FinishedEvent_CannotBeEditedButCanBeClosed()
    {
        await Assert.ThrowsAsync<ConflictException>(
            () => _eventService.UpdateEventAsync(FinishedWorkshopId, ValidUpdateRequest()));

        var closed = await _eventService.CloseEventAsync(FinishedWorkshopId);

        Assert.Equal(EventStatus.Closed, closed.Status);
    }

    [Fact]
    public async Task ClosingAnAlreadyClosedEvent_IsConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() => _eventService.CloseEventAsync(ClosedMeetupId));

        Assert.Equal(ErrorCodes.EventClosed, exception.ErrorCode);
    }

    [Fact]
    public async Task UpdatingEvent_SavesNewDetails()
    {
        var updated = await _eventService.UpdateEventAsync(TechFestId, ValidUpdateRequest());

        Assert.Equal("Tech Fest 2027 (Extended)", updated.Title);
        Assert.Equal(new DateOnly(2027, 1, 15), TechFest().EndDate);
    }

    [Fact]
    public async Task BR12_NewDatesThatExcludeExistingShifts_AreRejected()
    {
        _shiftRepository.SavedShifts.Add(new Shift
        {
            Id = 1,
            EventId = TechFestId,
            StartTime = new DateTime(2027, 1, 12, 9, 0, 0),
            EndTime = new DateTime(2027, 1, 12, 13, 0, 0)
        });
        var request = ValidUpdateRequest();
        request.StartDate = new DateOnly(2027, 1, 13);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _eventService.UpdateEventAsync(TechFestId, request));

        Assert.Equal(ErrorCodes.EventDatesExcludeShifts, exception.ErrorCode);
    }

    [Fact]
    public async Task JoinableEvents_ExcludeClosedFinishedAndAlreadyJoinedEvents()
    {
        var karansEvent = await _eventService.CreateEventAsync(KaranId, ValidCreateRequest());

        var joinable = await _eventService.GetJoinableEventsAsync(KaranId);

        Assert.Equal([TechFestId], joinable.Select(evt => evt.EventId));
        Assert.DoesNotContain(joinable, evt => evt.EventId == karansEvent.EventId);
    }

    private Event TechFest() => _eventRepository.SavedEvents.Single(evt => evt.Id == TechFestId);

    private static CreateEventRequest ValidCreateRequest() => new()
    {
        Title = "Spring Hackathon",
        Venue = "Block C",
        StartDate = new DateOnly(2027, 3, 5),
        EndDate = new DateOnly(2027, 3, 6),
        MatchingStrategy = MatchingStrategyType.LeastLoaded
    };

    private static UpdateEventRequest ValidUpdateRequest() => new()
    {
        Title = "Tech Fest 2027 (Extended)",
        Venue = "Main Campus",
        StartDate = new DateOnly(2027, 1, 12),
        EndDate = new DateOnly(2027, 1, 15)
    };
}
