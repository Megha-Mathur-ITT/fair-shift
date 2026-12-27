using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _pendingUsers = [];

    public List<User> SavedUsers { get; } = [];

    public int SaveCount { get; private set; }

    public Task<bool> EmailExistsAsync(string email) =>
        Task.FromResult(SavedUsers.Any(user => user.Email == email));

    public Task<bool> ExistsAsync(int userId) =>
        Task.FromResult(SavedUsers.Any(user => user.Id == userId));

    public Task<User?> FindWithMembershipsByEmailAsync(string email) =>
        Task.FromResult(SavedUsers.FirstOrDefault(user => user.Email == email));

    public Task<User?> FindWithMembershipsByIdAsync(int userId) =>
        Task.FromResult(SavedUsers.FirstOrDefault(user => user.Id == userId));

    public Task<User?> FindWithSkillsAndAvailabilityAsync(int userId) =>
        Task.FromResult(SavedUsers.FirstOrDefault(user => user.Id == userId));

    public Task<List<User>> GetActiveVolunteersOfEventAsync(int eventId) =>
        Task.FromResult(SavedUsers
            .Where(user => user.AccountStatus == AccountStatus.Active
                && user.EventMemberships.Any(member => member.EventId == eventId && member.Role == EventRole.Volunteer))
            .OrderBy(user => user.Name)
            .ToList());

    public Task<List<User>> GetVolunteersOfEventAsync(int eventId) =>
        Task.FromResult(SavedUsers
            .Where(user => user.EventMemberships.Any(member =>
                member.EventId == eventId && member.Role == EventRole.Volunteer))
            .OrderBy(user => user.Name)
            .ToList());

    public Task<List<User>> GetWithMembershipsAsync(AccountStatus? accountStatus = null) =>
        Task.FromResult(SavedUsers
            .Where(user => accountStatus == null || user.AccountStatus == accountStatus)
            .OrderBy(user => user.Name)
            .ToList());

    public Task<int> CountActivePlatformAdminsAsync() =>
        Task.FromResult(SavedUsers.Count(IsActiveAdmin));

    public Task<bool> IsActivePlatformAdminAsync(int userId) =>
        Task.FromResult(SavedUsers.Any(user => user.Id == userId && IsActiveAdmin(user)));

    public void Add(User user) => _pendingUsers.Add(user);

    public Task SaveChangesAsync()
    {
        foreach (var user in _pendingUsers)
        {
            user.Id = SavedUsers.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            SavedUsers.Add(user);
        }

        _pendingUsers.Clear();
        SaveCount++;
        return Task.CompletedTask;
    }

    private static bool IsActiveAdmin(User user) =>
        user.IsPlatformAdmin && user.AccountStatus == AccountStatus.Active;
}
