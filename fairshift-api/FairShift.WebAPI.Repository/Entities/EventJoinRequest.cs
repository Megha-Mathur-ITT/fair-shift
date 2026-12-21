using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class EventJoinRequest : IReviewableRequest
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }
    public string? Message { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }

    public Event Event { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
}
