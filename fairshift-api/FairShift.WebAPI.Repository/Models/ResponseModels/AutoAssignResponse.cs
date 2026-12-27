namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AutoAssignResponse(
    int Assigned,
    int Rejected,
    int UnfilledShifts,
    IReadOnlyList<UnfilledShiftResponse> Unfilled,
    IReadOnlyList<AutoAssignFailureResponse> Failures
);
