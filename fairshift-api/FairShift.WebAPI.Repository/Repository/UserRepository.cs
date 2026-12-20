using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class UserRepository : IUserRepository
{
    private readonly FairShiftDbContext _dbContext;

    public UserRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string email) =>
        _dbContext.Users.AnyAsync(user => user.Email == email);

    public Task<User?> FindWithMembershipsByEmailAsync(string email) =>
        UsersWithMemberships().FirstOrDefaultAsync(user => user.Email == email);

    public Task<User?> FindWithMembershipsByIdAsync(int userId) =>
        UsersWithMemberships().FirstOrDefaultAsync(user => user.Id == userId);

    public void Add(User user) => _dbContext.Users.Add(user);

    public Task SaveChangesAsync() => _dbContext.SaveChangesAsync();

    private IQueryable<User> UsersWithMemberships() =>
        _dbContext.Users
            .Include(user => user.EventMemberships)
            .ThenInclude(membership => membership.Event);
}
