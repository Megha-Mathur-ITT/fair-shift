using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal interface IAssignmentNotifier
{
    Task NotifyAssignedAsync(Assignment assignment);
    Task NotifyRemovedAsync(Assignment assignment);
}
