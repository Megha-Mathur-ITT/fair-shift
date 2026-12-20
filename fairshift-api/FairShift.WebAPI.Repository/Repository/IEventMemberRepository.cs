using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventMemberRepository
{
    Task<bool> HasRoleAsync(int eventId, int userId, EventRole role);
}
