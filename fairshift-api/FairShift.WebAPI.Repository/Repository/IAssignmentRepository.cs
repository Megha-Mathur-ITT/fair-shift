using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Repository.Repository;

/// <summary>"Active" means Pending or Confirmed: the assignment holds a slot on the shift.</summary>
public interface IAssignmentRepository
{
    /// <summary>Includes each volunteer with their skills.</summary>
    Task<List<Assignment>> GetActiveForShiftAsync(int shiftId);

    /// <summary>Includes the shift; skips cancelled shifts.</summary>
    Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds);
}
