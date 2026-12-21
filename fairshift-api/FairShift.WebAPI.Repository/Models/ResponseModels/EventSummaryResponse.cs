using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventSummaryResponse(
    int EventId,
    string Title,
    DateOnly StartDate,
    DateOnly EndDate,
    EventStatus Status
);
