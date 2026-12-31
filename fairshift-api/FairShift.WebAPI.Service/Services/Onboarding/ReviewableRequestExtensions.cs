using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Onboarding;

internal readonly record struct ReviewStamp(int ReviewerUserId, DateTime ReviewedAt, string? Note);

internal static class ReviewableRequestExtensions
{
    public static void EnsurePending(this IReviewableRequest request)
    {
        if (request.Status != ReviewStatus.Pending)
        {
            var outcome = request.Status.ToString().ToLowerInvariant();
            throw new ConflictException(
                string.Format(ResponseMessages.RequestAlreadyReviewed, outcome),
                ErrorCodes.RequestAlreadyReviewed);
        }
    }

    public static void RecordReview(this IReviewableRequest request, ReviewStatus outcome, ReviewStamp stamp)
    {
        request.Status = outcome;
        request.ReviewedByUserId = stamp.ReviewerUserId;
        request.ReviewedAt = stamp.ReviewedAt;
        request.ReviewNote = stamp.Note;
    }
}
