using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

/// <summary>Reads assignments straight from the shifts saved in the shift repository.</summary>
internal class InMemoryAssignmentRepository : IAssignmentRepository
{
    private readonly InMemoryShiftRepository _shiftRepository;

    public InMemoryAssignmentRepository(InMemoryShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public Task<List<Assignment>> GetActiveForShiftAsync(int shiftId) =>
        Task.FromResult(ActiveAssignments().Where(assignment => assignment.ShiftId == shiftId).ToList());

    public Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds) =>
        Task.FromResult(ActiveAssignments()
            .Where(assignment => volunteerIds.Contains(assignment.VolunteerId) && !assignment.Shift.IsCancelled)
            .ToList());

    private IEnumerable<Assignment> ActiveAssignments() =>
        _shiftRepository.SavedShifts
            .SelectMany(shift => shift.Assignments)
            .Where(assignment => assignment.Status is AssignmentStatus.Pending or AssignmentStatus.Confirmed);
}
