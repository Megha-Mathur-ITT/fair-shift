namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record AvailabilityWindowResponse(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime
);
