using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventReportSummaryResponse(
    int EventId,
    string Title,
    EventStatus Status,
    int RequiredPlaces,
    int FilledPlaces,
    int UnderstaffedShiftCount,
    IReadOnlyList<VolunteerHoursResponse> Volunteers);
