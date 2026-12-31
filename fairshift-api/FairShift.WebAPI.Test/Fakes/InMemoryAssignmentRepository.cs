using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryAssignmentRepository : IAssignmentRepository
{
    private readonly InMemoryShiftRepository _shiftRepository;
    private readonly List<Assignment> _pendingAssignments = [];

    public InMemoryAssignmentRepository(InMemoryShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public int SaveCount { get; private set; }

    public Task<List<Assignment>> GetActiveForShiftAsync(int shiftId) =>
        Task.FromResult(ActiveAssignments().Where(assignment => assignment.ShiftId == shiftId).ToList());

    public Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds) =>
        Task.FromResult(ActiveAssignments()
            .Where(assignment => volunteerIds.Contains(assignment.VolunteerId) && !assignment.Shift.IsCancelled)
            .ToList());

    public Task<List<Assignment>> GetActiveForVolunteerAsync(int volunteerId) =>
        Task.FromResult(ActiveAssignments()
            .Where(assignment => assignment.VolunteerId == volunteerId && !assignment.Shift.IsCancelled)
            .OrderBy(assignment => assignment.Shift.StartTime)
            .ThenBy(assignment => assignment.Shift.Title)
            .ToList());

    public Task<List<Assignment>> GetOverduePendingAsync(DateTime utcNow) =>
        Task.FromResult(AllAssignments()
            .Where(assignment => assignment.Status == AssignmentStatus.Pending
                && assignment.ResponseDeadline != null
                && assignment.ResponseDeadline < utcNow)
            .ToList());

    public Task<Assignment?> FindByIdAsync(int assignmentId) =>
        Task.FromResult(AllAssignments().FirstOrDefault(assignment => assignment.Id == assignmentId));

    public Task<int?> FindEventIdAsync(int assignmentId) =>
        Task.FromResult(AllAssignments().FirstOrDefault(assignment => assignment.Id == assignmentId)?.Shift.EventId);

    public void Add(Assignment assignment) => _pendingAssignments.Add(assignment);

    public Task SaveChangesAsync()
    {
        foreach (var assignment in _pendingAssignments)
        {
            assignment.Id = AllAssignments().Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            _shiftRepository.SavedShifts.Single(shift => shift.Id == assignment.ShiftId).Assignments.Add(assignment);
        }

        _pendingAssignments.Clear();
        SaveCount++;
        return Task.CompletedTask;
    }

    private IEnumerable<Assignment> AllAssignments() =>
        _shiftRepository.SavedShifts.SelectMany(shift => shift.Assignments);

    private IEnumerable<Assignment> ActiveAssignments() =>
        AllAssignments().Where(assignment => assignment.Status is AssignmentStatus.Pending or AssignmentStatus.Confirmed);
}
