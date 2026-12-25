using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IShiftRepository
{
    Task<List<Shift>> GetByEventAsync(int eventId);

    Task<Shift?> FindByIdAsync(int shiftId);

    Task<List<Shift>> GetUpcomingInVolunteeredEventsAsync(int userId, DateTime startsAfter);

    Task<int?> FindEventIdAsync(int shiftId);
    void Add(Shift shift);
    Task SaveChangesAsync();
}
