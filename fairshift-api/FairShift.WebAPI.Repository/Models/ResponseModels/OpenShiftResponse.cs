namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record OpenShiftResponse(
    int ShiftId,
    int EventId,
    string EventTitle,
    string Title,
    DateTime StartTime,
    DateTime EndTime,
    string? RequiredSkillName,
    int Headcount,
    int OpenPlaces
);
