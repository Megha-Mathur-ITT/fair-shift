using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

/// <summary>Links each saved shift to its event, like EF's Include(shift => shift.Event).</summary>
internal class InMemoryShiftRepository : IShiftRepository
{
    private readonly InMemoryEventRepository _eventRepository;
    private readonly List<Shift> _pendingShifts = [];

    public InMemoryShiftRepository(InMemoryEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public List<Shift> SavedShifts { get; } = [];

    public Task<List<Shift>> GetByEventAsync(int eventId) =>
        Task.FromResult(SavedShifts.Where(shift => shift.EventId == eventId).OrderBy(shift => shift.StartTime).ToList());

    public Task<Shift?> FindByIdAsync(int shiftId) =>
        Task.FromResult(SavedShifts.FirstOrDefault(shift => shift.Id == shiftId));

    public Task<List<Shift>> GetUpcomingInVolunteeredEventsAsync(int userId, DateTime startsAfter) =>
        Task.FromResult(SavedShifts
            .Where(shift => !shift.IsCancelled
                && shift.StartTime > startsAfter
                && shift.Event.Status != EventStatus.Closed
                && shift.Event.Members.Any(member => member.UserId == userId && member.Role == EventRole.Volunteer))
            .OrderBy(shift => shift.StartTime)
            .ToList());

    public Task<int?> FindEventIdAsync(int shiftId) =>
        Task.FromResult(SavedShifts.FirstOrDefault(shift => shift.Id == shiftId)?.EventId);

    public void Add(Shift shift) => _pendingShifts.Add(shift);

    public Task SaveChangesAsync()
    {
        foreach (var shift in _pendingShifts)
        {
            shift.Id = SavedShifts.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            shift.Event = _eventRepository.SavedEvents.Single(evt => evt.Id == shift.EventId);
            SavedShifts.Add(shift);
        }

        _pendingShifts.Clear();
        return Task.CompletedTask;
    }
}
