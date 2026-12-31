using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Shifts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ShiftsController : ControllerBase
{
    private readonly IShiftService _shiftService;

    public ShiftsController(IShiftService shiftService)
    {
        _shiftService = shiftService;
    }

    [HttpGet("events/{eventId:int}/shifts")]
    [Authorize(Policy = AuthorizationPolicies.EventViewer)]
    public Task<IReadOnlyList<ShiftResponse>> GetShifts(int eventId)
    {
        return _shiftService.GetShiftsAsync(eventId);
    }

    [HttpPost("events/{eventId:int}/shifts")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public async Task<ActionResult<ShiftResponse>> CreateShift(int eventId, SaveShiftRequest request)
    {
        var shift = await _shiftService.CreateShiftAsync(eventId, request);
        return StatusCode(StatusCodes.Status201Created, shift);
    }

    [HttpGet("shifts/{shiftId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventViewer)]
    public Task<ShiftDetailResponse> GetShift(int shiftId)
    {
        return _shiftService.GetShiftAsync(shiftId);
    }

    [HttpPut("shifts/{shiftId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public Task<ShiftUpdateResponse> UpdateShift(int shiftId, SaveShiftRequest request)
    {
        return _shiftService.UpdateShiftAsync(shiftId, request);
    }

    [HttpDelete("shifts/{shiftId:int}")]
    [Authorize(Policy = AuthorizationPolicies.EventCoordinator)]
    public async Task<IActionResult> CancelShift(int shiftId)
    {
        await _shiftService.CancelShiftAsync(shiftId);
        return NoContent();
    }
}
