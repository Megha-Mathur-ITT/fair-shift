using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public interface IReviewableRequest
{
    ReviewStatus Status { get; set; }
    int? ReviewedByUserId { get; set; }
    DateTime? ReviewedAt { get; set; }
    string? ReviewNote { get; set; }
}
