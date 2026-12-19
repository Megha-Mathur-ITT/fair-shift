using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class ReactivationRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Message { get; set; }
    public ReactivationRequestStatus Status { get; set; } = ReactivationRequestStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? AdminNote { get; set; }

    public User User { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
}
