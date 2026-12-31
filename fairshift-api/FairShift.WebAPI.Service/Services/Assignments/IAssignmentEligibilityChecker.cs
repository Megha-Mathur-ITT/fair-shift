using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal interface IAssignmentEligibilityChecker
{
    Task<User> EnsureCanTakeAsync(Shift shift, int volunteerId);
}
