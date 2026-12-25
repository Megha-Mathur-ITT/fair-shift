using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class AvailabilityWindowRepository : IAvailabilityWindowRepository
{
    private readonly FairShiftDbContext _dbContext;

    public AvailabilityWindowRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<AvailabilityWindow>> GetByUserAsync(int userId)
    {
        return _dbContext.AvailabilityWindows
            .Where(window => window.UserId == userId)
            .OrderBy(window => window.DayOfWeek)
            .ThenBy(window => window.StartTime)
            .ToListAsync();
    }

    public void AddRange(IEnumerable<AvailabilityWindow> windows)
    {
        _dbContext.AvailabilityWindows.AddRange(windows);
    }

    public void RemoveRange(IEnumerable<AvailabilityWindow> windows)
    {
        _dbContext.AvailabilityWindows.RemoveRange(windows);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
