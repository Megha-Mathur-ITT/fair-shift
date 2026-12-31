using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Shifts;

public interface IShiftService
{
    Task<IReadOnlyList<ShiftResponse>> GetShiftsAsync(int eventId);

    Task<ShiftDetailResponse> GetShiftAsync(int shiftId);

    Task<ShiftResponse> CreateShiftAsync(int eventId, SaveShiftRequest request);
    Task<ShiftUpdateResponse> UpdateShiftAsync(int shiftId, SaveShiftRequest request);
    Task CancelShiftAsync(int shiftId);
}
