using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventMemberRepository : IEventMemberRepository
{
    private readonly List<EventMember> _pendingAdds = [];
    private readonly List<EventMember> _pendingRemovals = [];

    public List<EventMember> SavedMembers { get; } = [];

    public Task<bool> HasRoleAsync(int eventId, int userId, EventRole role) =>
        Task.FromResult(SavedMembers.Any(member =>
            member.EventId == eventId && member.UserId == userId && member.Role == role));

    public Task<EventMember?> FindByEventAndUserAsync(int eventId, int userId) =>
        Task.FromResult(SavedMembers.FirstOrDefault(member => member.EventId == eventId && member.UserId == userId));

    public void Add(EventMember member) => _pendingAdds.Add(member);

    public void Remove(EventMember member) => _pendingRemovals.Add(member);

    public Task SaveChangesAsync()
    {
        SavedMembers.AddRange(_pendingAdds);
        SavedMembers.RemoveAll(_pendingRemovals.Contains);
        _pendingAdds.Clear();
        _pendingRemovals.Clear();
        return Task.CompletedTask;
    }
}
