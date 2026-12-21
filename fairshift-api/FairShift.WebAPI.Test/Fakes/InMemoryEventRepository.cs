using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventRepository : IEventRepository
{
    public List<Event> SavedEvents { get; } = [];

    public Task<Event?> FindByIdAsync(int eventId) =>
        Task.FromResult(SavedEvents.FirstOrDefault(evt => evt.Id == eventId));

    public Task<List<Event>> GetAllAsync() => Task.FromResult(SavedEvents.ToList());

    public Task<List<Event>> GetCoordinatedByUserAsync(int userId) =>
        Task.FromResult(SavedEvents
            .Where(evt => evt.Members.Any(member => member.UserId == userId && member.Role == EventRole.Coordinator))
            .ToList());
}
