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

    public VolunteersController(IAvailabilityService availabilityService, IOpenShiftService openShiftService)
    {
        _availabilityService = availabilityService;
        _openShiftService = openShiftService;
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
}
