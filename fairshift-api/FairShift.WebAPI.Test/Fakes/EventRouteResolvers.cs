using FairShift.WebAPI.Authorization;

namespace FairShift.WebAPI.Test.Fakes;

internal static class EventRouteResolvers
{
       public static EventRouteResolver ForEventRoutesOnly()
    {
        var eventRepository = new InMemoryEventRepository();
        var shiftRepository = new InMemoryShiftRepository(eventRepository);
        return new EventRouteResolver(
            shiftRepository,
            new InMemoryEventJoinRequestRepository(eventRepository, new InMemoryUserRepository()),
            new InMemoryAssignmentRepository(shiftRepository));
    }
}
