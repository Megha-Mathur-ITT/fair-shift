using FairShift.WebAPI.Authorization;

namespace FairShift.WebAPI.Test.Fakes;

internal static class EventRouteResolvers
{
       public static EventRouteResolver ForEventRoutesOnly()
    {
        var eventRepository = new InMemoryEventRepository();
        return new EventRouteResolver(
            new InMemoryShiftRepository(eventRepository),
            new InMemoryEventJoinRequestRepository(eventRepository, new InMemoryUserRepository()));
    }
}
