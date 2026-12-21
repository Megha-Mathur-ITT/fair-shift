using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IReactivationRequestRepository
{
    Task<ReactivationRequest?> FindWithUserByIdAsync(int requestId);
    Task<bool> HasPendingRequestForUserAsync(int userId);
    Task<List<ReactivationRequest>> GetByStatusWithUsersAsync(ReactivationRequestStatus status);
    void Add(ReactivationRequest request);
    Task SaveChangesAsync();
}
