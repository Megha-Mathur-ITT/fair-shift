namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventCoverageResponse(
    int EventId,
    string EventTitle,
    int RequiredPlaces,
    int FilledPlaces,
    int UnderstaffedShiftCount,
    IReadOnlyList<ShiftCoverageResponse> Shifts);
