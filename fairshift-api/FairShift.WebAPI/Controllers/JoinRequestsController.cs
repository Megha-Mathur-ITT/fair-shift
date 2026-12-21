using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Onboarding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class JoinRequestsController : ControllerBase
{
    private readonly IEventJoinRequestService _eventJoinRequestService;

    public JoinRequestsController(IEventJoinRequestService eventJoinRequestService)
    {
        _eventJoinRequestService = eventJoinRequestService;
    }

    [HttpPost("events/{eventId:int}/join-requests")]
    public async Task<ActionResult<EventJoinRequestResponse>> SubmitJoinRequest(
        int eventId,
        SubmitEventJoinRequest request)
    {
        var joinRequest = await _eventJoinRequestService.SubmitJoinRequestAsync(eventId, User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, joinRequest);
    }

    [HttpGet("events/{eventId:int}/join-requests")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<IReadOnlyList<EventJoinRequestResponse>> GetJoinRequests(
        int eventId,
        [FromQuery] ReviewStatus status = ReviewStatus.Pending)
    {
        return _eventJoinRequestService.GetJoinRequestsAsync(eventId, status);
    }

    [HttpGet("join-requests/mine")]
    public Task<IReadOnlyList<EventJoinRequestResponse>> GetMyJoinRequests()
    {
        return _eventJoinRequestService.GetMyJoinRequestsAsync(User.GetUserId());
    }

    [HttpPost("join-requests/{joinRequestId:int}/approve")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<EventJoinRequestResponse> ApproveJoinRequest(int joinRequestId, ReviewDecisionRequest? review)
    {
        return _eventJoinRequestService.ApproveJoinRequestAsync(
            joinRequestId,
            User.GetUserId(),
            review ?? new ReviewDecisionRequest());
    }

    [HttpPost("join-requests/{joinRequestId:int}/reject")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<EventJoinRequestResponse> RejectJoinRequest(int joinRequestId, ReviewDecisionRequest? review)
    {
        return _eventJoinRequestService.RejectJoinRequestAsync(
            joinRequestId,
            User.GetUserId(),
            review ?? new ReviewDecisionRequest());
    }
}
