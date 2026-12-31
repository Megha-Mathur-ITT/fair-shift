using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventJoinRequestRepository
{
    Task<EventJoinRequest?> FindByIdAsync(int requestId);
    Task<int?> FindEventIdAsync(int requestId);
    Task<bool> HasPendingAsync(int eventId, int userId);
    Task<List<EventJoinRequest>> GetByEventAndStatusAsync(int eventId, ReviewStatus status);
    Task<List<EventJoinRequest>> GetByUserAsync(int userId);
    void Add(EventJoinRequest request);
    Task SaveChangesAsync();
}
