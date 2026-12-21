using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/members")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public class EventMembersController : ControllerBase
{
    private readonly IEventMembershipService _eventMembershipService;

    public EventMembersController(IEventMembershipService eventMembershipService)
    {
        _eventMembershipService = eventMembershipService;
    }

    [HttpPut("{userId:int}")]
    public Task<EventMembershipResponse> GrantEventMembership(
        int eventId,
        int userId,
        GrantEventMembershipRequest request)
    {
        return _eventMembershipService.GrantMembershipAsync(eventId, userId, request.Role!.Value);
    }

    [HttpDelete("{userId:int}")]
    public async Task<IActionResult> RevokeEventMembership(int eventId, int userId)
    {
        await _eventMembershipService.RevokeMembershipAsync(eventId, userId);
        return NoContent();
    }
}
