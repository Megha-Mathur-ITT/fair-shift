using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<bool> ExistsAsync(int userId);
    Task<User?> FindWithMembershipsByEmailAsync(string email);
    Task<User?> FindWithMembershipsByIdAsync(int userId);
    Task<User?> FindWithSkillsAndAvailabilityAsync(int userId);

    Task<List<User>> GetActiveVolunteersOfEventAsync(int eventId);

    Task<List<User>> GetVolunteersOfEventAsync(int eventId);

    Task<List<User>> GetWithMembershipsAsync(AccountStatus? accountStatus = null);
    Task<int> CountActivePlatformAdminsAsync();
    Task<bool> IsActivePlatformAdminAsync(int userId);
    void Add(User user);
    Task SaveChangesAsync();
}
