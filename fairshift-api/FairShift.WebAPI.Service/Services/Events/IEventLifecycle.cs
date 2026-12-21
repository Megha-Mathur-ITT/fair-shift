using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Events;

/// <summary>
/// Moves events Scheduled → InProgress → Completed by calendar date and guards finished events.
/// Closed is never set here; only the coordinator closes an event.
/// </summary>
internal interface IEventLifecycle
{
    Task<Event> GetCurrentAsync(int eventId);
    Task<Event> GetChangeableAsync(int eventId);
    Task RefreshStatusesAsync(IReadOnlyCollection<Event> events);
    EventStatus CalendarStatusOf(Event @event);
    void EnsureAcceptsChanges(Event @event);
    bool AcceptsChanges(Event @event);
    DateOnly Today();
}
