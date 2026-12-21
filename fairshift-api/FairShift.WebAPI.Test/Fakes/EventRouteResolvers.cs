using FairShift.WebAPI.Authorization;

namespace FairShift.WebAPI.Test.Fakes;

internal static class EventRouteResolvers
{
    /// <summary>Resolves only "eventId" routes; shift and join-request lookups find nothing.</summary>
    public static EventRouteResolver ForEventRoutesOnly()
    {
        var eventRepository = new InMemoryEventRepository();
        return new EventRouteResolver(
            new InMemoryShiftRepository(eventRepository),
            new InMemoryEventJoinRequestRepository(eventRepository, new InMemoryUserRepository()));
    }
}
