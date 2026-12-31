using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Events;

internal class EventLifecycle : IEventLifecycle
{
    private readonly IEventRepository _eventRepository;
    private readonly TimeProvider _timeProvider;

    public EventLifecycle(IEventRepository eventRepository, TimeProvider timeProvider)
    {
        _eventRepository = eventRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Event> GetCurrentAsync(int eventId)
    {
        var @event = await _eventRepository.FindByIdAsync(eventId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.EventNotFound, eventId));

        await RefreshStatusesAsync([@event]);
        return @event;
    }

    public async Task<Event> GetChangeableAsync(int eventId)
    {
        var @event = await GetCurrentAsync(eventId);
        EnsureAcceptsChanges(@event);
        return @event;
    }

    public async Task RefreshStatusesAsync(IReadOnlyCollection<Event> events)
    {
        var outdatedEvents = events.Where(@event => @event.Status != CalendarStatusOf(@event)).ToList();
        if (outdatedEvents.Count == 0)
        {
            return;
        }

        foreach (var @event in outdatedEvents)
        {
            @event.Status = CalendarStatusOf(@event);
        }
        await _eventRepository.SaveChangesAsync();
    }

    public EventStatus CalendarStatusOf(Event @event)
    {
        var today = Today();
        if (@event.Status == EventStatus.Closed)
        {
            return EventStatus.Closed;
        }
        if (today < @event.StartDate)
        {
            return EventStatus.Scheduled;
        }
        return today > @event.EndDate ? EventStatus.Completed : EventStatus.InProgress;
    }

    public void EnsureAcceptsChanges(Event @event)
    {
        switch (@event.Status)
        {
            case EventStatus.Closed:
                throw new ConflictException(
                    string.Format(ResponseMessages.EventClosed, @event.Title), ErrorCodes.EventClosed);
            case EventStatus.Completed:
                throw new ConflictException(
                    string.Format(ResponseMessages.EventCompleted, @event.Title), ErrorCodes.EventCompleted);
        }
    }

    public bool AcceptsChanges(Event @event)
    {
        return @event.Status is EventStatus.Scheduled or EventStatus.InProgress;
    }

    public DateOnly Today()
    {
        return DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
    }
}
