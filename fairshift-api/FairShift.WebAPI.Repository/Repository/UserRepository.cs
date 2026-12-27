using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class UserRepository : IUserRepository
{
    private readonly FairShiftDbContext _dbContext;

    public UserRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _dbContext.Users.AnyAsync(user => user.Email == email);
    }

    public Task<bool> ExistsAsync(int userId)
    {
        return _dbContext.Users.AnyAsync(user => user.Id == userId);
    }

    public Task<User?> FindWithMembershipsByEmailAsync(string email)
    {
        return UsersWithMemberships().FirstOrDefaultAsync(user => user.Email == email);
    }

    public Task<User?> FindWithMembershipsByIdAsync(int userId)
    {
        return UsersWithMemberships().FirstOrDefaultAsync(user => user.Id == userId);
    }

    public Task<User?> FindWithSkillsAndAvailabilityAsync(int userId)
    {
        return _dbContext.Users
            .Include(user => user.UserSkills)
            .Include(user => user.AvailabilityWindows)
            .AsSplitQuery()
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public Task<List<User>> GetActiveVolunteersOfEventAsync(int eventId)
    {
        return _dbContext.Users
            .Include(user => user.UserSkills)
            .ThenInclude(userSkill => userSkill.Skill)
            .Include(user => user.AvailabilityWindows)
            .Where(user => user.AccountStatus == AccountStatus.Active
                && user.EventMemberships.Any(member => member.EventId == eventId && member.Role == EventRole.Volunteer))
            .OrderBy(user => user.Name)
            .AsSplitQuery()
            .ToListAsync();
    }

    public Task<List<User>> GetVolunteersOfEventAsync(int eventId)
    {
        return _dbContext.Users
            .Where(user => user.EventMemberships.Any(member =>
                member.EventId == eventId && member.Role == EventRole.Volunteer))
            .OrderBy(user => user.Name)
            .ToListAsync();
    }

    public Task<List<User>> GetWithMembershipsAsync(AccountStatus? accountStatus = null)
    {
        return UsersWithMemberships()
            .Where(user => accountStatus == null || user.AccountStatus == accountStatus)
            .OrderBy(user => user.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<int> CountActivePlatformAdminsAsync()
    {
        return _dbContext.Users.CountAsync(user =>
            user.IsPlatformAdmin && user.AccountStatus == AccountStatus.Active);
    }

    public Task<bool> IsActivePlatformAdminAsync(int userId)
    {
        return _dbContext.Users.AnyAsync(user =>
            user.Id == userId && user.IsPlatformAdmin && user.AccountStatus == AccountStatus.Active);
    }

    public void Add(User user)
    {
        _dbContext.Users.Add(user);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<User> UsersWithMemberships()
    {
        return _dbContext.Users
            .Include(user => user.EventMemberships)
            .ThenInclude(membership => membership.Event);
    }
}
