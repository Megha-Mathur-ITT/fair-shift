using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventMemberRepository
{
    Task<bool> HasRoleAsync(int eventId, int userId, EventRole role);
    Task<bool> HasRoleOnAnyEventAsync(int userId, EventRole role);
    Task<EventMember?> FindByEventAndUserAsync(int eventId, int userId);
    Task<List<int>> GetUserIdsWithRoleAsync(int eventId, EventRole role);
    void Add(EventMember member);
    Task SaveChangesAsync();
}
