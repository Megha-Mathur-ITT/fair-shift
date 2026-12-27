using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Assignments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/assignments/{assignmentId:int}")]
[Authorize]
public class VolunteerAssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public VolunteerAssignmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpPost("accept")]
    [Authorize(Policy = AuthorizationPolicies.EventVolunteer)]
    public Task<AssignmentResponse> Accept(int assignmentId)
    {
        return _assignmentService.AcceptAsync(assignmentId, User.GetUserId());
    }

    [HttpPost("decline")]
    [Authorize(Policy = AuthorizationPolicies.EventVolunteer)]
    public async Task<IActionResult> Decline(int assignmentId)
    {
        await _assignmentService.DeclineAsync(assignmentId, User.GetUserId());
        return NoContent();
    }
}
