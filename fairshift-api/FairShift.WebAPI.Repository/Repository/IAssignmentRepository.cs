using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

public interface IAssignmentRepository
{
    Task<List<Assignment>> GetActiveForShiftAsync(int shiftId);

    Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds);

    void Add(Assignment assignment);
    Task SaveChangesAsync();
}
