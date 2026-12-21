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
[Route("api/event-proposals")]
[Authorize]
public class EventProposalsController : ControllerBase
{
    private readonly IEventProposalService _eventProposalService;

    public EventProposalsController(IEventProposalService eventProposalService)
    {
        _eventProposalService = eventProposalService;
    }

    [HttpPost]
    public async Task<ActionResult<EventProposalResponse>> SubmitProposal(SubmitEventProposalRequest request)
    {
        var proposal = await _eventProposalService.SubmitProposalAsync(User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, proposal);
    }

    [HttpGet("mine")]
    public Task<IReadOnlyList<EventProposalResponse>> GetMyProposals()
    {
        return _eventProposalService.GetMyProposalsAsync(User.GetUserId());
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IReadOnlyList<EventProposalResponse>> GetProposals(
        [FromQuery] ReviewStatus status = ReviewStatus.Pending)
    {
        return _eventProposalService.GetProposalsAsync(status);
    }

    [HttpPost("{proposalId:int}/approve")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<EventProposalResponse> ApproveProposal(int proposalId, ReviewDecisionRequest? review)
    {
        return _eventProposalService.ApproveProposalAsync(
            proposalId,
            User.GetUserId(),
            review ?? new ReviewDecisionRequest());
    }

    [HttpPost("{proposalId:int}/reject")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<EventProposalResponse> RejectProposal(int proposalId, ReviewDecisionRequest? review)
    {
        return _eventProposalService.RejectProposalAsync(
            proposalId,
            User.GetUserId(),
            review ?? new ReviewDecisionRequest());
    }
}
