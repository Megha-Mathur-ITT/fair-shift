using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Volunteers;

public interface IOpenShiftService
{
    Task<IReadOnlyList<OpenShiftResponse>> GetOpenShiftsAsync(int volunteerId);
}
