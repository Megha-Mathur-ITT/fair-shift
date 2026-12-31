using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IAssignmentRepository
{
    Task<List<Assignment>> GetActiveForShiftAsync(int shiftId);

    Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds);

    Task<List<Assignment>> GetActiveForVolunteerAsync(int volunteerId);

    Task<List<Assignment>> GetOverduePendingAsync(DateTime utcNow);

    Task<Assignment?> FindByIdAsync(int assignmentId);

    Task<int?> FindEventIdAsync(int assignmentId);

    void Add(Assignment assignment);
    Task SaveChangesAsync();
}
