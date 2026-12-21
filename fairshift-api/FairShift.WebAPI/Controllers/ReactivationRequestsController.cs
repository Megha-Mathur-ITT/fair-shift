using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Reactivation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/reactivation-requests")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public class ReactivationRequestsController : ControllerBase
{
    private readonly IReactivationService _reactivationService;

    public ReactivationRequestsController(IReactivationService reactivationService)
    {
        _reactivationService = reactivationService;
    }

    [HttpGet]
    public Task<IReadOnlyList<ReactivationRequestResponse>> GetReactivationRequests(
        [FromQuery] ReactivationRequestStatus status = ReactivationRequestStatus.Pending)
    {
        return _reactivationService.GetReactivationRequestsAsync(status);
    }

    [HttpPost("{requestId:int}/approve")]
    public Task<ReactivationRequestResponse> ApproveReactivationRequest(
        int requestId,
        ReviewReactivationRequest? review)
    {
        return _reactivationService.ApproveReactivationRequestAsync(
            requestId,
            User.GetUserId(),
            review ?? new ReviewReactivationRequest());
    }

    [HttpPost("{requestId:int}/reject")]
    public Task<ReactivationRequestResponse> RejectReactivationRequest(
        int requestId,
        ReviewReactivationRequest? review)
    {
        return _reactivationService.RejectReactivationRequestAsync(
            requestId,
            User.GetUserId(),
            review ?? new ReviewReactivationRequest());
    }
}
