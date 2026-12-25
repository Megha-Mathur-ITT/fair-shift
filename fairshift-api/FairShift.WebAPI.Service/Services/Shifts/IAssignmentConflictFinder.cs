using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal interface IAssignmentConflictFinder
{
    Task<IReadOnlyList<string>> FindConflictsAsync(Shift shift);
}
