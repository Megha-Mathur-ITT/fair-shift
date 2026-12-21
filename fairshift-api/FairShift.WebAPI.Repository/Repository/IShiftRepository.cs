using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IShiftRepository
{
    /// <summary>Includes required skill and assignments, ordered by start time.</summary>
    Task<List<Shift>> GetByEventAsync(int eventId);

    /// <summary>Includes event, required skill and assignments.</summary>
    Task<Shift?> FindByIdAsync(int shiftId);

    Task<int?> FindEventIdAsync(int shiftId);
    void Add(Shift shift);
    Task SaveChangesAsync();
}
