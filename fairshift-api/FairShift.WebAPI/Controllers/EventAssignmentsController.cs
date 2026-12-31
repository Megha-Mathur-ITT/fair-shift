using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Assignments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/assignments")]
[Authorize]
public class EventAssignmentsController : ControllerBase
{
    private readonly IAutoAssignService _autoAssignService;

    public EventAssignmentsController(IAutoAssignService autoAssignService)
    {
        _autoAssignService = autoAssignService;
    }

    [HttpPost("auto")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<AutoAssignResponse> AutoAssign(int eventId)
    {
        return _autoAssignService.AutoAssignAsync(eventId, User.GetUserId());
    }
}
