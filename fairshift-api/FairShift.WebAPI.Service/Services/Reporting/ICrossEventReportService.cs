using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Reporting;

public interface ICrossEventReportService
{
    Task<CrossEventReportResponse> GetCrossEventReportAsync();
}
