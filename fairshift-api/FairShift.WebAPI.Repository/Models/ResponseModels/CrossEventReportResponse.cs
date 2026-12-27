namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record CrossEventReportResponse(IReadOnlyList<EventReportSummaryResponse> Events);
