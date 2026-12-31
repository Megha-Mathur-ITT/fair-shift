using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Events;

internal class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly TimeProvider _timeProvider;

    public EventService(
        IEventRepository eventRepository,
        IShiftRepository shiftRepository,
        IUserRepository userRepository,
        IEventLifecycle eventLifecycle,
        TimeProvider timeProvider)
    {
        _eventRepository = eventRepository;
        _shiftRepository = shiftRepository;
        _userRepository = userRepository;
        _eventLifecycle = eventLifecycle;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<EventResponse>> GetEventsVisibleToUserAsync(int userId)
    {
        var events = await _userRepository.IsActivePlatformAdminAsync(userId)
            ? await _eventRepository.GetAllAsync()
            : await _eventRepository.GetCoordinatedByUserAsync(userId);

        await _eventLifecycle.RefreshStatusesAsync(events);
        return events.Select(ToResponse).ToList();
    }

    public async Task<IReadOnlyList<EventResponse>> GetJoinableEventsAsync(int userId)
    {
        var events = await _eventRepository.GetNotClosedWithoutMemberAsync(userId);

        await _eventLifecycle.RefreshStatusesAsync(events);
        return events.Where(_eventLifecycle.AcceptsChanges).Select(ToResponse).ToList();
    }

    public async Task<EventResponse> GetEventAsync(int eventId)
    {
        return ToResponse(await _eventLifecycle.GetCurrentAsync(eventId));
    }

    public async Task<EventResponse> CreateEventAsync(int creatorUserId, CreateEventRequest request)
    {
        var dates = ToDateRange(request);
        dates.EnsureStartsOnOrAfter(_eventLifecycle.Today());

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var @event = new Event
        {
            MatchingStrategy = request.MatchingStrategy!.Value,
            CreatedByUserId = creatorUserId,
            CreatedAt = now
        };
        ApplyDetails(@event, request, dates);
        @event.Members.Add(new EventMember { UserId = creatorUserId, Role = EventRole.Coordinator, CreatedAt = now });

        _eventRepository.Add(@event);
        await _eventRepository.SaveChangesAsync();
        return ToResponse(@event);
    }

    public async Task<EventResponse> UpdateEventAsync(int eventId, UpdateEventRequest request)
    {
        var @event = await _eventLifecycle.GetChangeableAsync(eventId);
        var dates = ToDateRange(request);
        await EnsureShiftsFitAsync(eventId, dates);

        ApplyDetails(@event, request, dates);
        @event.UpdatedAt = _timeProvider.GetUtcNow().UtcDateTime;
        await _eventRepository.SaveChangesAsync();
        return ToResponse(@event);
    }

    public async Task<EventResponse> ChangeMatchingStrategyAsync(int eventId, MatchingStrategyType matchingStrategy)
    {
        var @event = await _eventLifecycle.GetChangeableAsync(eventId);

        @event.MatchingStrategy = matchingStrategy;
        @event.UpdatedAt = _timeProvider.GetUtcNow().UtcDateTime;
        await _eventRepository.SaveChangesAsync();
        return ToResponse(@event);
    }

    public async Task<EventResponse> CloseEventAsync(int eventId)
    {
        var @event = await _eventLifecycle.GetCurrentAsync(eventId);
        if (@event.Status == EventStatus.Closed)
        {
            throw new ConflictException(
                string.Format(ResponseMessages.EventClosed, @event.Title), ErrorCodes.EventClosed);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        @event.Status = EventStatus.Closed;
        @event.ClosedAt = now;
        @event.UpdatedAt = now;
        await _eventRepository.SaveChangesAsync();
        return ToResponse(@event);
    }

    private static EventDateRange ToDateRange(UpdateEventRequest request)
    {
        return EventDateRange.Between(request.StartDate!.Value, request.EndDate!.Value);
    }

    private async Task EnsureShiftsFitAsync(int eventId, EventDateRange dates)
    {
        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        var outsideCount = shifts.Count(shift => !shift.IsCancelled && !dates.Contains(shift.StartTime, shift.EndTime));
        if (outsideCount > 0)
        {
            throw new ConflictException(
                string.Format(ResponseMessages.EventDatesExcludeShifts, outsideCount),
                ErrorCodes.EventDatesExcludeShifts);
        }
    }

    private void ApplyDetails(Event @event, UpdateEventRequest request, EventDateRange dates)
    {
        @event.Title = request.Title.Trim();
        @event.Venue = request.Venue.Trim();
        @event.StartDate = dates.FirstDay;
        @event.EndDate = dates.LastDay;
        @event.Status = _eventLifecycle.CalendarStatusOf(@event);
    }

    private EventResponse ToResponse(Event @event)
    {
        return new EventResponse(
            @event.Id,
            @event.Title,
            @event.Venue,
            @event.StartDate,
            @event.EndDate,
            @event.MatchingStrategy,
            @event.Status,
            _eventLifecycle.AcceptsChanges(@event));
    }
}
