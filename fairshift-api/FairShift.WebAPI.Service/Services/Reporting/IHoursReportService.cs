using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Reporting;

public interface IHoursReportService
{
    Task<HoursReportResponse> GetHoursAsync(int eventId);
}
