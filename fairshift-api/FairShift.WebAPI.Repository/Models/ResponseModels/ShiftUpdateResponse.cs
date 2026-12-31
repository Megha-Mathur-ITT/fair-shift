namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record ShiftUpdateResponse(ShiftResponse Shift, IReadOnlyList<string> AssignmentConflicts);
