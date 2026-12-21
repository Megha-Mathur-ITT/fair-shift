using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventMemberRepository
{
    Task<bool> HasRoleAsync(int eventId, int userId, EventRole role);
    Task<EventMember?> FindByEventAndUserAsync(int eventId, int userId);
    void Add(EventMember member);
    void Remove(EventMember member);
    Task SaveChangesAsync();
}
