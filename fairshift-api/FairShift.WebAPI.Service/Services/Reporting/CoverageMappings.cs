using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Assignments;

namespace FairShift.WebAPI.Service.Services.Reporting;

internal static class CoverageMappings
{
    public static EventCoverageResponse ToEventCoverage(Event @event, IReadOnlyList<Shift> shifts)
    {
        var liveShifts = shifts.Where(shift => !shift.IsCancelled).Select(ToShiftCoverage).ToList();
        return new EventCoverageResponse(
            @event.Id,
            @event.Title,
            liveShifts.Sum(shift => shift.Headcount),
            liveShifts.Sum(shift => shift.FilledCount),
            liveShifts.Count(shift => shift.IsUnderstaffed),
            liveShifts);
    }

    public static ShiftCoverageResponse ToShiftCoverage(Shift shift)
    {
        var filledCount = shift.PlacesTaken();
        return new ShiftCoverageResponse(
            shift.Id,
            shift.Title,
            shift.StartTime,
            shift.EndTime,
            shift.RequiredSkill?.Name,
            shift.Headcount,
            filledCount,
            CountByStatus(shift, AssignmentStatus.Confirmed),
            CountByStatus(shift, AssignmentStatus.Pending),
            filledCount < shift.Headcount);
    }

    private static int CountByStatus(Shift shift, AssignmentStatus status)
    {
        return shift.Assignments.Count(assignment => assignment.Status == status);
    }
}
