namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record VolunteerHoursResponse(
    int VolunteerId,
    string VolunteerName,
    double ConfirmedHours,
    double PendingHours,
    double TotalHours);
