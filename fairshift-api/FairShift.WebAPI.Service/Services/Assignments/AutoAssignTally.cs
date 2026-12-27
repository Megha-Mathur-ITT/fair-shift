using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AutoAssignTally
{
    private readonly List<AutoAssignFailureResponse> _failures = [];
    private int _assigned;

    public void RecordAssigned()
    {
        _assigned++;
    }

    public void RecordFailure(Shift shift, User volunteer, IReadOnlyList<string> reasons)
    {
        _failures.Add(new AutoAssignFailureResponse(shift.Id, shift.Title, volunteer.Id, volunteer.Name, reasons));
    }

    public AutoAssignResponse ToResponse(IReadOnlyList<UnfilledShiftResponse> unfilled)
    {
        return new AutoAssignResponse(_assigned, _failures.Count, unfilled.Count, unfilled, _failures);
    }
}
