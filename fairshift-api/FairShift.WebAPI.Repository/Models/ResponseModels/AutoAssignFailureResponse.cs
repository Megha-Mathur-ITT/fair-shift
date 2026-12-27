namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AutoAssignFailureResponse(
    int ShiftId,
    string ShiftTitle,
    int VolunteerId,
    string VolunteerName,
    IReadOnlyList<string> Reasons
);
