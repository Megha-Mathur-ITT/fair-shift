using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Assignments;

public interface IAssignmentService
{
    Task<AssignmentResponse> AssignAsync(int shiftId, int volunteerId, int coordinatorUserId);

    Task<AssignmentResponse> ApplyAsync(int shiftId, int volunteerId);

    Task RemoveAsync(int shiftId, int volunteerId, int coordinatorUserId);
}
