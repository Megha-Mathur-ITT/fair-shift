using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record EventProposalResponse(
    int ProposalId,
    RequesterResponse Requester,
    string Title,
    string Venue,
    DateOnly StartDate,
    DateOnly EndDate,
    MatchingStrategyType MatchingStrategy,
    string? Message,
    ReviewStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string? ReviewNote,
    int? CreatedEventId
);
