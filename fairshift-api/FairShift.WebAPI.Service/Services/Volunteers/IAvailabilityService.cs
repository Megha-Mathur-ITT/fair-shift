using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Volunteers;

public interface IAvailabilityService
{
    Task<IReadOnlyList<AvailabilityWindowResponse>> GetAvailabilityAsync(int userId);

    Task<IReadOnlyList<AvailabilityWindowResponse>> ReplaceAvailabilityAsync(
        int userId,
        IReadOnlyList<AvailabilityWindowRequest> windows);
}
