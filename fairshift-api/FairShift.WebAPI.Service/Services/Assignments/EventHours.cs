using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal static class EventHours
{
    public static IReadOnlyDictionary<int, double> ByVolunteer(
        IReadOnlyCollection<int> volunteerIds,
        IEnumerable<Assignment> assignments,
        int eventId)
    {
        var hoursByVolunteerId = volunteerIds.ToDictionary(volunteerId => volunteerId, _ => 0d);
        var heldOnEvent = assignments.Where(assignment =>
            assignment.Shift.EventId == eventId && assignment.Status.HoldsSlot());

        foreach (var group in heldOnEvent.GroupBy(assignment => assignment.VolunteerId))
        {
            if (hoursByVolunteerId.ContainsKey(group.Key))
            {
                hoursByVolunteerId[group.Key] = group.Sum(assignment => assignment.Shift.Duration().TotalHours);
            }
        }

        return hoursByVolunteerId;
    }
}
