using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Events;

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
