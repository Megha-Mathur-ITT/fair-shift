using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/events")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public Task<IReadOnlyList<EventResponse>> GetEvents()
    {
        return _eventService.GetEventsVisibleToUserAsync(User.GetUserId());
    }

    [HttpGet("joinable")]
    public Task<IReadOnlyList<EventResponse>> GetJoinableEvents()
    {
        return _eventService.GetJoinableEventsAsync(User.GetUserId());
    }

    [HttpGet("{eventId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventViewer)]
    public Task<EventResponse> GetEvent(int eventId)
    {
        return _eventService.GetEventAsync(eventId);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.EventCreator)]
    public async Task<ActionResult<EventResponse>> CreateEvent(CreateEventRequest request)
    {
        var createdEvent = await _eventService.CreateEventAsync(User.GetUserId(), request);
        return CreatedAtAction(nameof(GetEvent), new { eventId = createdEvent.EventId }, createdEvent);
    }

    [HttpPut("{eventId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<EventResponse> UpdateEvent(int eventId, UpdateEventRequest request)
    {
        return _eventService.UpdateEventAsync(eventId, request);
    }

    [HttpPut("{eventId:int}/strategy")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<EventResponse> ChangeMatchingStrategy(int eventId, UpdateMatchingStrategyRequest request)
    {
        return _eventService.ChangeMatchingStrategyAsync(eventId, request.MatchingStrategy!.Value);
    }

    [HttpPost("{eventId:int}/close")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<EventResponse> CloseEvent(int eventId)
    {
        return _eventService.CloseEventAsync(eventId);
    }
}
