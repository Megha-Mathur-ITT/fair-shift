using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Onboarding;

internal class EventProposalService : IEventProposalService
{
    private readonly IEventProposalRepository _eventProposalRepository;
    private readonly IEventService _eventService;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly TimeProvider _timeProvider;

    public EventProposalService(
        IEventProposalRepository eventProposalRepository,
        IEventService eventService,
        IEventLifecycle eventLifecycle,
        TimeProvider timeProvider)
    {
        _eventProposalRepository = eventProposalRepository;
        _eventService = eventService;
        _eventLifecycle = eventLifecycle;
        _timeProvider = timeProvider;
    }

    public async Task<EventProposalResponse> SubmitProposalAsync(int userId, SubmitEventProposalRequest request)
    {
        if (await _eventProposalRepository.HasPendingForUserAsync(userId))
        {
            throw new ConflictException(
                ResponseMessages.EventProposalAlreadyPending,
                ErrorCodes.EventProposalAlreadyPending);
        }
        var dates = EventDateRange.Between(request.StartDate!.Value, request.EndDate!.Value);
        dates.EnsureStartsOnOrAfter(_eventLifecycle.Today());

        var proposal = new EventProposal
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Venue = request.Venue.Trim(),
            StartDate = dates.FirstDay,
            EndDate = dates.LastDay,
            MatchingStrategy = request.MatchingStrategy!.Value,
            Message = request.Message.TrimToNull(),
            Status = ReviewStatus.Pending,
            CreatedAt = UtcNow()
        };
        _eventProposalRepository.Add(proposal);
        await _eventProposalRepository.SaveChangesAsync();

        return (await GetProposalAsync(proposal.Id)).ToResponse();
    }

    public async Task<IReadOnlyList<EventProposalResponse>> GetProposalsAsync(ReviewStatus status)
    {
        var proposals = await _eventProposalRepository.GetByStatusAsync(status);
        return proposals.Select(proposal => proposal.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<EventProposalResponse>> GetMyProposalsAsync(int userId)
    {
        var proposals = await _eventProposalRepository.GetByUserAsync(userId);
        return proposals.Select(proposal => proposal.ToResponse()).ToList();
    }

    /// <summary>Dates are checked again because a proposal can wait days for review.</summary>
    public async Task<EventProposalResponse> ApproveProposalAsync(
        int proposalId,
        int reviewerUserId,
        ReviewDecisionRequest review)
    {
        var proposal = await GetPendingProposalAsync(proposalId);
        var createdEvent = await _eventService.CreateEventAsync(proposal.UserId, ToCreateEventRequest(proposal));

        proposal.CreatedEventId = createdEvent.EventId;
        return await SaveReviewAsync(proposal, ReviewStatus.Approved, Stamp(reviewerUserId, review));
    }

    public async Task<EventProposalResponse> RejectProposalAsync(
        int proposalId,
        int reviewerUserId,
        ReviewDecisionRequest review)
    {
        var proposal = await GetPendingProposalAsync(proposalId);
        return await SaveReviewAsync(proposal, ReviewStatus.Rejected, Stamp(reviewerUserId, review));
    }

    private async Task<EventProposal> GetProposalAsync(int proposalId)
    {
        return await _eventProposalRepository.FindByIdAsync(proposalId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.EventProposalNotFound, proposalId));
    }

    private async Task<EventProposal> GetPendingProposalAsync(int proposalId)
    {
        var proposal = await GetProposalAsync(proposalId);
        proposal.EnsurePending();
        return proposal;
    }

    private async Task<EventProposalResponse> SaveReviewAsync(
        EventProposal proposal,
        ReviewStatus outcome,
        ReviewStamp stamp)
    {
        proposal.RecordReview(outcome, stamp);
        await _eventProposalRepository.SaveChangesAsync();
        return proposal.ToResponse();
    }

    private ReviewStamp Stamp(int reviewerUserId, ReviewDecisionRequest review)
    {
        return new ReviewStamp(reviewerUserId, UtcNow(), review.ReviewNote.TrimToNull());
    }

    private static CreateEventRequest ToCreateEventRequest(EventProposal proposal)
    {
        return new CreateEventRequest
        {
            Title = proposal.Title,
            Venue = proposal.Venue,
            StartDate = proposal.StartDate,
            EndDate = proposal.EndDate,
            MatchingStrategy = proposal.MatchingStrategy
        };
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
