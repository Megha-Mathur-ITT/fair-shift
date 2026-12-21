using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal static class AssignmentStatusExtensions
{
    public static bool HoldsSlot(this AssignmentStatus status)
    {
        return status is AssignmentStatus.Pending or AssignmentStatus.Confirmed;
    }
}
