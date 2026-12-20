using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<User?> FindWithMembershipsByEmailAsync(string email);
    Task<User?> FindWithMembershipsByIdAsync(int userId);
    void Add(User user);
    Task SaveChangesAsync();
}
