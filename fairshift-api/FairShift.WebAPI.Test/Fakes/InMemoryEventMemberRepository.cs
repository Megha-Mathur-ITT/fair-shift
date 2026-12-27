using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventMemberRepository : IEventMemberRepository
{
    private readonly List<EventMember> _pendingAdds = [];

    public List<EventMember> SavedMembers { get; } = [];

    public Task<bool> HasRoleAsync(int eventId, int userId, EventRole role) =>
        Task.FromResult(SavedMembers.Any(member =>
            member.EventId == eventId && member.UserId == userId && member.Role == role));

    public Task<bool> HasRoleOnAnyEventAsync(int userId, EventRole role) =>
        Task.FromResult(SavedMembers.Any(member => member.UserId == userId && member.Role == role));

    public Task<EventMember?> FindByEventAndUserAsync(int eventId, int userId) =>
        Task.FromResult(SavedMembers.FirstOrDefault(member => member.EventId == eventId && member.UserId == userId));

    public Task<List<int>> GetUserIdsWithRoleAsync(int eventId, EventRole role) =>
        Task.FromResult(SavedMembers
            .Where(member => member.EventId == eventId && member.Role == role)
            .Select(member => member.UserId)
            .ToList());

    public void Add(EventMember member) => _pendingAdds.Add(member);

    public Task SaveChangesAsync()
    {
        SavedMembers.AddRange(_pendingAdds);
        _pendingAdds.Clear();
        return Task.CompletedTask;
    }
}
