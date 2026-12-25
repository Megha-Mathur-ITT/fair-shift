namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record ShiftDetailResponse(
    ShiftResponse Shift,
    string EventTitle,
    bool AcceptsVolunteerChanges,
    IReadOnlyList<AssignmentResponse> Assignments
);
