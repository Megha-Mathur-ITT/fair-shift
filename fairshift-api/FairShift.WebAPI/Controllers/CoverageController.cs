using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Reporting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/events/{eventId:int}")]
[Authorize]
public class CoverageController : ControllerBase
{
    private readonly ICoverageService _coverageService;
    private readonly IHoursReportService _hoursReportService;

    public CoverageController(ICoverageService coverageService, IHoursReportService hoursReportService)
    {
        _coverageService = coverageService;
        _hoursReportService = hoursReportService;
    }

    [HttpGet("coverage")]
    [Authorize(Policy = AuthorizationPolicies.EventViewer)]
    public Task<EventCoverageResponse> GetCoverage(int eventId)
    {
        return _coverageService.GetCoverageAsync(eventId);
    }

    [HttpGet("reports/hours")]
    [Authorize(Policy = AuthorizationPolicies.EventViewer)]
    public Task<HoursReportResponse> GetHours(int eventId)
    {
        return _hoursReportService.GetHoursAsync(eventId);
    }
}
