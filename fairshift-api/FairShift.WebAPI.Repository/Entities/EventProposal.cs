using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class EventProposal : IReviewableRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public MatchingStrategyType MatchingStrategy { get; set; } = MatchingStrategyType.LeastLoaded;
    public string? Message { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
    public int? CreatedEventId { get; set; }

    public User User { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
    public Event? CreatedEvent { get; set; }
}
