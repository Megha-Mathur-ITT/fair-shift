using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Reporting;

internal static class HoursMappings
{
    public static HoursReportResponse ToHoursReport(
        Event @event,
        IReadOnlyList<User> volunteers,
        IReadOnlyList<Shift> shifts)
    {
        var hours = volunteers
            .Select(volunteer => ToVolunteerHours(volunteer, shifts))
            .OrderByDescending(row => row.TotalHours)
            .ThenBy(row => row.VolunteerName)
            .ToList();

        return new HoursReportResponse(
            @event.Id,
            @event.Title,
            hours.Sum(row => row.TotalHours),
            AverageHours(hours),
            hours);
    }

    public static VolunteerHoursResponse ToVolunteerHours(User volunteer, IReadOnlyList<Shift> shifts)
    {
        var confirmedHours = HoursHeldBy(volunteer.Id, shifts, AssignmentStatus.Confirmed);
        var pendingHours = HoursHeldBy(volunteer.Id, shifts, AssignmentStatus.Pending);
        return new VolunteerHoursResponse(
            volunteer.Id,
            volunteer.Name,
            confirmedHours,
            pendingHours,
            confirmedHours + pendingHours);
    }

    private static double HoursHeldBy(int volunteerId, IReadOnlyList<Shift> shifts, AssignmentStatus status)
    {
        return shifts
            .Where(shift => !shift.IsCancelled)
            .Where(shift => HoldsWithStatus(shift, volunteerId, status))
            .Sum(shift => shift.Duration().TotalHours);
    }

    private static bool HoldsWithStatus(Shift shift, int volunteerId, AssignmentStatus status)
    {
        return shift.Assignments.Any(assignment =>
            assignment.VolunteerId == volunteerId && assignment.Status == status);
    }

    private static double AverageHours(IReadOnlyList<VolunteerHoursResponse> hours)
    {
        return hours.Count == 0 ? 0 : hours.Average(row => row.TotalHours);
    }
}
