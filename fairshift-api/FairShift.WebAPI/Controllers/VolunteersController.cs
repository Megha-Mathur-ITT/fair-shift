using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/volunteers/me")]
[Authorize]
public class VolunteersController : ControllerBase
{
    private readonly IAvailabilityService _availabilityService;
    private readonly IOpenShiftService _openShiftService;
    private readonly IMyShiftsService _myShiftsService;

    public VolunteersController(
        IAvailabilityService availabilityService,
        IOpenShiftService openShiftService,
        IMyShiftsService myShiftsService)
    {
        _availabilityService = availabilityService;
        _openShiftService = openShiftService;
        _myShiftsService = myShiftsService;
    }

    [HttpGet("availability")]
    public Task<IReadOnlyList<AvailabilityWindowResponse>> GetMyAvailability()
    {
        return _availabilityService.GetAvailabilityAsync(User.GetUserId());
    }

    [HttpPut("availability")]
    public Task<IReadOnlyList<AvailabilityWindowResponse>> ReplaceMyAvailability(UpdateAvailabilityRequest request)
    {
        return _availabilityService.ReplaceAvailabilityAsync(User.GetUserId(), request.Windows);
    }

    [HttpGet("open-shifts")]
    public Task<IReadOnlyList<OpenShiftResponse>> GetMyOpenShifts()
    {
        return _openShiftService.GetOpenShiftsAsync(User.GetUserId());
    }

    [HttpGet("shifts")]
    public Task<MyShiftsResponse> GetMyShifts()
    {
        return _myShiftsService.GetMyShiftsAsync(User.GetUserId());
    }
}
