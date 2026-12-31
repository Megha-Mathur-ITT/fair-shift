using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventResponse(
    int EventId,
    string Title,
    string Venue,
    DateOnly StartDate,
    DateOnly EndDate,
    MatchingStrategyType MatchingStrategy,
    EventStatus Status,
    bool AcceptsChanges
);
