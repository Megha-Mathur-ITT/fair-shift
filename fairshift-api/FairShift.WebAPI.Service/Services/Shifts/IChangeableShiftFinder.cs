using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal interface IChangeableShiftFinder
{
    Task<Shift> GetChangeableAsync(int shiftId);
}
