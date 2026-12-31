using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Reporting;

public interface ICoverageService
{
    Task<EventCoverageResponse> GetCoverageAsync(int eventId);
}
