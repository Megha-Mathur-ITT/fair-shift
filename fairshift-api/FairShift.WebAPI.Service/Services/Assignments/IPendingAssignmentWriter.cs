using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal interface IPendingAssignmentWriter
{
    Task<Assignment> SavePendingAsync(Shift shift, User volunteer, int coordinatorUserId);
}
