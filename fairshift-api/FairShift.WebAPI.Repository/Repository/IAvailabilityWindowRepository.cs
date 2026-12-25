using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IAvailabilityWindowRepository
{
    Task<List<AvailabilityWindow>> GetByUserAsync(int userId);
    void AddRange(IEnumerable<AvailabilityWindow> windows);
    void RemoveRange(IEnumerable<AvailabilityWindow> windows);
    Task SaveChangesAsync();
}
