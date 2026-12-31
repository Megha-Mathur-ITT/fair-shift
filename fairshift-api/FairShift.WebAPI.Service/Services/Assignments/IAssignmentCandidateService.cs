using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Assignments;

public interface IAssignmentCandidateService
{
        Task<IReadOnlyList<AssignmentCandidateResponse>> GetCandidatesAsync(int shiftId);
}
