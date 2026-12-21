using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Authorization;

/// <summary>Finds which event a request targets, from an "eventId", "shiftId" or "joinRequestId" route value.</summary>
public class EventRouteResolver
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IEventJoinRequestRepository _eventJoinRequestRepository;

    public EventRouteResolver(
        IShiftRepository shiftRepository,
        IEventJoinRequestRepository eventJoinRequestRepository)
    {
        _shiftRepository = shiftRepository;
        _eventJoinRequestRepository = eventJoinRequestRepository;
    }

    public async Task<int?> FindEventIdAsync(object? resource)
    {
        if (resource is not HttpContext httpContext)
        {
            return null;
        }
        if (TryReadRouteId(httpContext, RouteParameters.EventId, out var eventId))
        {
            return eventId;
        }
        if (TryReadRouteId(httpContext, RouteParameters.ShiftId, out var shiftId))
        {
            return await _shiftRepository.FindEventIdAsync(shiftId);
        }
        return TryReadRouteId(httpContext, RouteParameters.JoinRequestId, out var joinRequestId)
            ? await _eventJoinRequestRepository.FindEventIdAsync(joinRequestId)
            : null;
    }

    private static bool TryReadRouteId(HttpContext httpContext, string routeKey, out int id)
    {
        return int.TryParse(httpContext.GetRouteValue(routeKey)?.ToString(), out id);
    }
}
