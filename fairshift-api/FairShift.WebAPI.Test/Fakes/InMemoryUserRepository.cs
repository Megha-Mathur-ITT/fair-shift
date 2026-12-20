using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _pendingUsers = [];

    public List<User> SavedUsers { get; } = [];

    public int SaveCount { get; private set; }

    public Task<bool> EmailExistsAsync(string email) =>
        Task.FromResult(SavedUsers.Any(user => user.Email == email));

    public Task<User?> FindWithMembershipsByEmailAsync(string email) =>
        Task.FromResult(SavedUsers.FirstOrDefault(user => user.Email == email));

    public Task<User?> FindWithMembershipsByIdAsync(int userId) =>
        Task.FromResult(SavedUsers.FirstOrDefault(user => user.Id == userId));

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
}
