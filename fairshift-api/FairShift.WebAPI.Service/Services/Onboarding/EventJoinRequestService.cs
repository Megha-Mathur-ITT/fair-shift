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

internal class EventJoinRequestService : IEventJoinRequestService
{
    private readonly IEventJoinRequestRepository _eventJoinRequestRepository;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly TimeProvider _timeProvider;

    public EventJoinRequestService(
        IEventJoinRequestRepository eventJoinRequestRepository,
        IEventMemberRepository eventMemberRepository,
        IEventLifecycle eventLifecycle,
        TimeProvider timeProvider)
    {
        _eventJoinRequestRepository = eventJoinRequestRepository;
        _eventMemberRepository = eventMemberRepository;
        _eventLifecycle = eventLifecycle;
        _timeProvider = timeProvider;
    }

    public async Task<EventJoinRequestResponse> SubmitJoinRequestAsync(
        int eventId,
        int userId,
        SubmitEventJoinRequest request)
    {
        var @event = await _eventLifecycle.GetChangeableAsync(eventId);
        if (await IsMemberAsync(eventId, userId))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.SelfAlreadyEventMember, @event.Title),
                ErrorCodes.AlreadyEventMember);
        }
        if (await _eventJoinRequestRepository.HasPendingAsync(eventId, userId))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.JoinRequestAlreadyPending, @event.Title),
                ErrorCodes.JoinRequestAlreadyPending);
        }

        var joinRequest = new EventJoinRequest
        {
            EventId = eventId,
            UserId = userId,
            Message = request.Message.TrimToNull(),
            Status = ReviewStatus.Pending,
            CreatedAt = UtcNow()
        };
        _eventJoinRequestRepository.Add(joinRequest);
        await _eventJoinRequestRepository.SaveChangesAsync();

        return (await GetJoinRequestAsync(joinRequest.Id)).ToResponse();
    }

    public async Task<IReadOnlyList<EventJoinRequestResponse>> GetJoinRequestsAsync(int eventId, ReviewStatus status)
    {
        var joinRequests = await _eventJoinRequestRepository.GetByEventAndStatusAsync(eventId, status);
        return joinRequests.Select(joinRequest => joinRequest.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<EventJoinRequestResponse>> GetMyJoinRequestsAsync(int userId)
    {
        var joinRequests = await _eventJoinRequestRepository.GetByUserAsync(userId);
        return joinRequests.Select(joinRequest => joinRequest.ToResponse()).ToList();
    }

    public async Task<EventJoinRequestResponse> ApproveJoinRequestAsync(
        int requestId,
        int reviewerUserId,
        ReviewDecisionRequest review)
    {
        var joinRequest = await GetPendingJoinRequestAsync(requestId);
        var @event = await _eventLifecycle.GetChangeableAsync(joinRequest.EventId);
        if (await IsMemberAsync(joinRequest.EventId, joinRequest.UserId))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.AlreadyEventMember, joinRequest.User.Name, @event.Title),
                ErrorCodes.AlreadyEventMember);
        }

        _eventMemberRepository.Add(new EventMember
        {
            EventId = joinRequest.EventId,
            UserId = joinRequest.UserId,
            Role = EventRole.Volunteer,
            CreatedAt = UtcNow()
        });
        await _eventMemberRepository.SaveChangesAsync();
        return await SaveReviewAsync(joinRequest, ReviewStatus.Approved, Stamp(reviewerUserId, review));
    }

    public async Task<EventJoinRequestResponse> RejectJoinRequestAsync(
        int requestId,
        int reviewerUserId,
        ReviewDecisionRequest review)
    {
        var joinRequest = await GetPendingJoinRequestAsync(requestId);
        return await SaveReviewAsync(joinRequest, ReviewStatus.Rejected, Stamp(reviewerUserId, review));
    }

    private async Task<bool> IsMemberAsync(int eventId, int userId)
    {
        return await _eventMemberRepository.FindByEventAndUserAsync(eventId, userId) is not null;
    }

    private async Task<EventJoinRequest> GetJoinRequestAsync(int requestId)
    {
        return await _eventJoinRequestRepository.FindByIdAsync(requestId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.JoinRequestNotFound, requestId));
    }

    private async Task<EventJoinRequest> GetPendingJoinRequestAsync(int requestId)
    {
        var joinRequest = await GetJoinRequestAsync(requestId);
        joinRequest.EnsurePending();
        return joinRequest;
    }

    private async Task<EventJoinRequestResponse> SaveReviewAsync(
        EventJoinRequest joinRequest,
        ReviewStatus outcome,
        ReviewStamp stamp)
    {
        joinRequest.RecordReview(outcome, stamp);
        await _eventJoinRequestRepository.SaveChangesAsync();
        return joinRequest.ToResponse();
    }

    private ReviewStamp Stamp(int reviewerUserId, ReviewDecisionRequest review)
    {
        return new ReviewStamp(reviewerUserId, UtcNow(), review.ReviewNote.TrimToNull());
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
