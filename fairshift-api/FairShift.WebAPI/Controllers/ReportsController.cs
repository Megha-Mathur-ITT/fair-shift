using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Reporting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public class ReportsController : ControllerBase
{
    private readonly ICrossEventReportService _crossEventReportService;

    public ReportsController(ICrossEventReportService crossEventReportService)
    {
        _crossEventReportService = crossEventReportService;
    }

    [HttpGet("cross-event")]
    public Task<CrossEventReportResponse> GetCrossEventReport()
    {
        return _crossEventReportService.GetCrossEventReportAsync();
    }
}
