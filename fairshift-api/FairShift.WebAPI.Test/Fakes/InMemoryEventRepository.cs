using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _pendingEvents = [];

    public List<Event> SavedEvents { get; } = [];

    public int SaveCount { get; private set; }

    public Task<Event?> FindByIdAsync(int eventId) =>
        Task.FromResult(SavedEvents.FirstOrDefault(evt => evt.Id == eventId));

    public Task<List<Event>> GetAllAsync() => Task.FromResult(SavedEvents.ToList());

    public Task<List<Event>> GetCoordinatedByUserAsync(int userId) =>
        Task.FromResult(SavedEvents
            .Where(evt => evt.Members.Any(member => member.UserId == userId && member.Role == EventRole.Coordinator))
            .ToList());

    public Task<List<Event>> GetNotClosedWithoutMemberAsync(int userId) =>
        Task.FromResult(SavedEvents
            .Where(evt => evt.Status != EventStatus.Closed && evt.Members.All(member => member.UserId != userId))
            .ToList());

    public void Add(Event @event) => _pendingEvents.Add(@event);

    public Task SaveChangesAsync()
    {
        foreach (var @event in _pendingEvents)
        {
            @event.Id = SavedEvents.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            SavedEvents.Add(@event);
        }

        _pendingEvents.Clear();
        SaveCount++;
        return Task.CompletedTask;
    }
}
