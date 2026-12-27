using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Assignments;

public interface IAutoAssignService
{
    Task<AutoAssignResponse> AutoAssignAsync(int eventId, int coordinatorUserId);
}
