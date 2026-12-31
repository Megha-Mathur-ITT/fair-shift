using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Volunteers;

public interface IMyShiftsService
{
    Task<MyShiftsResponse> GetMyShiftsAsync(int volunteerId);
}
