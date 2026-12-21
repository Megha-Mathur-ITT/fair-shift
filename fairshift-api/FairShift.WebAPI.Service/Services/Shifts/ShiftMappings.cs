using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal static class ShiftMappings
{
    public static ShiftResponse ToResponse(Shift shift)
    {
        return new ShiftResponse(
            shift.Id,
            shift.EventId,
            shift.Title,
            shift.StartTime,
            shift.EndTime,
            shift.RequiredSkillId,
            shift.RequiredSkill?.Name,
            shift.Headcount,
            CountAssignments(shift, AssignmentStatus.Confirmed),
            CountAssignments(shift, AssignmentStatus.Pending),
            shift.IsCancelled);
    }

    private static int CountAssignments(Shift shift, AssignmentStatus status)
    {
        return shift.Assignments.Count(assignment => assignment.Status == status);
    }
}
