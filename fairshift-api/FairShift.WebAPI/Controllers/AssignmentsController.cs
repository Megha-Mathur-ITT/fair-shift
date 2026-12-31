using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Assignments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/shifts/{shiftId:int}")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;
    private readonly IAssignmentCandidateService _assignmentCandidateService;

    public AssignmentsController(
        IAssignmentService assignmentService,
        IAssignmentCandidateService assignmentCandidateService)
    {
        _assignmentService = assignmentService;
        _assignmentCandidateService = assignmentCandidateService;
    }

    [HttpGet("candidates")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<IReadOnlyList<AssignmentCandidateResponse>> GetCandidates(int shiftId)
    {
        return _assignmentCandidateService.GetCandidatesAsync(shiftId);
    }

    [HttpPost("assignments")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public async Task<ActionResult<AssignmentResponse>> AssignVolunteer(int shiftId, AssignVolunteerRequest request)
    {
        var assignment = await _assignmentService.AssignAsync(shiftId, request.VolunteerId!.Value, User.GetUserId());
        return StatusCode(StatusCodes.Status201Created, assignment);
    }

    [HttpDelete("assignments/{volunteerId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public async Task<IActionResult> RemoveVolunteer(int shiftId, int volunteerId)
    {
        await _assignmentService.RemoveAsync(shiftId, volunteerId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("apply")]
    [Authorize(Policy = AuthorizationPolicies.EventVolunteer)]
    public async Task<ActionResult<AssignmentResponse>> Apply(int shiftId)
    {
        var assignment = await _assignmentService.ApplyAsync(shiftId, User.GetUserId());
        return StatusCode(StatusCodes.Status201Created, assignment);
    }
}
