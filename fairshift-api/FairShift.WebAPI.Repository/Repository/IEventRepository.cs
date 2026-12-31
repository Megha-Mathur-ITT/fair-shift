using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventRepository
{
    Task<Event?> FindByIdAsync(int eventId);
    Task<List<Event>> GetAllAsync();
    Task<List<Event>> GetCoordinatedByUserAsync(int userId);
    Task<List<Event>> GetNotClosedWithoutMemberAsync(int userId);
    void Add(Event @event);
    Task SaveChangesAsync();
}
