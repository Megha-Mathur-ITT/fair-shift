using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal static class AssignmentMappings
{
    public static AssignmentResponse ToResponse(this Assignment assignment)
    {
        return new AssignmentResponse(
            assignment.Id,
            assignment.ShiftId,
            assignment.VolunteerId,
            assignment.Volunteer.Name,
            assignment.Status,
            assignment.CreatedAt.AsUtc(),
            assignment.ResponseDeadline.AsUtc());
    }
}
