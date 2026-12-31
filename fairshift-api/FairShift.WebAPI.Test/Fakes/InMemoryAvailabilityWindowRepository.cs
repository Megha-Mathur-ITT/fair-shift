using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryAvailabilityWindowRepository : IAvailabilityWindowRepository
{
    private readonly List<AvailabilityWindow> _pendingAdds = [];
    private readonly List<AvailabilityWindow> _pendingRemovals = [];

    public List<AvailabilityWindow> SavedWindows { get; } = [];

    public Task<List<AvailabilityWindow>> GetByUserAsync(int userId) =>
        Task.FromResult(SavedWindows
            .Where(window => window.UserId == userId)
            .OrderBy(window => window.DayOfWeek)
            .ThenBy(window => window.StartTime)
            .ToList());

    public void AddRange(IEnumerable<AvailabilityWindow> windows) => _pendingAdds.AddRange(windows);

    public void RemoveRange(IEnumerable<AvailabilityWindow> windows) => _pendingRemovals.AddRange(windows);

    public Task SaveChangesAsync()
    {
        SavedWindows.RemoveAll(_pendingRemovals.Contains);
        SavedWindows.AddRange(_pendingAdds);

        _pendingAdds.Clear();
        _pendingRemovals.Clear();
        return Task.CompletedTask;
    }
}
