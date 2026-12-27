namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record HoursReportResponse(
    int EventId,
    string EventTitle,
    double TotalHours,
    double AverageHours,
    IReadOnlyList<VolunteerHoursResponse> Volunteers);
