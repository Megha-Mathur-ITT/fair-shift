using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal static class ShiftAssignmentExtensions
{
    public static bool IsHeldBy(this Shift shift, int volunteerId)
    {
        return shift.Assignments.Any(assignment =>
            assignment.VolunteerId == volunteerId && assignment.Status.HoldsSlot());
    }

    public static int PlacesTaken(this Shift shift)
    {
        return shift.Assignments.Count(assignment => assignment.Status.HoldsSlot());
    }
}
