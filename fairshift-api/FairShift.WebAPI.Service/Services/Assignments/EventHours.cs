using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal static class EventHours
{
    public static IReadOnlyDictionary<int, double> ByVolunteer(
        IEnumerable<Assignment> assignments,
        int eventId)
    {
        return assignments
            .Where(assignment => assignment.Shift.EventId == eventId && assignment.Status.HoldsSlot())
            .GroupBy(assignment => assignment.VolunteerId)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(assignment => assignment.Shift.Duration().TotalHours));
    }
}
