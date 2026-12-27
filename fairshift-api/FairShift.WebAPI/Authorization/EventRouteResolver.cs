using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Authorization;

public class EventRouteResolver
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IEventJoinRequestRepository _eventJoinRequestRepository;
    private readonly IAssignmentRepository _assignmentRepository;

    public EventRouteResolver(
        IShiftRepository shiftRepository,
        IEventJoinRequestRepository eventJoinRequestRepository,
        IAssignmentRepository assignmentRepository)
    {
        _shiftRepository = shiftRepository;
        _eventJoinRequestRepository = eventJoinRequestRepository;
        _assignmentRepository = assignmentRepository;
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
        if (TryReadRouteId(httpContext, RouteParameters.JoinRequestId, out var joinRequestId))
        {
            return await _eventJoinRequestRepository.FindEventIdAsync(joinRequestId);
        }
        return TryReadRouteId(httpContext, RouteParameters.AssignmentId, out var assignmentId)
            ? await _assignmentRepository.FindEventIdAsync(assignmentId)
            : null;
    }

    private static bool TryReadRouteId(HttpContext httpContext, string routeKey, out int id)
    {
        return int.TryParse(httpContext.GetRouteValue(routeKey)?.ToString(), out id);
    }
}
