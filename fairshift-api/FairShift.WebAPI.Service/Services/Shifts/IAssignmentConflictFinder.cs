using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Shifts;

/// <summary>Re-checks a changed shift's current assignments. Reports conflicts; never removes anyone (A6).</summary>
internal interface IAssignmentConflictFinder
{
    Task<IReadOnlyList<string>> FindConflictsAsync(Shift shift);
}
