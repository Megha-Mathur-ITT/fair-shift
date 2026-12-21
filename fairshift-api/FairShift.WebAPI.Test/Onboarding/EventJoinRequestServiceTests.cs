using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Onboarding;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Onboarding;

public class EventJoinRequestServiceTests
{
    private const int TechFestId = 1;
    private const int ClosedMeetupId = 3;
    private const int FinishedWorkshopId = 4;
    private const int KaranId = 10;
    private const int PriyaId = 13;

    private readonly InMemoryEventMemberRepository _memberRepository = new();
    private readonly EventJoinRequestService _joinRequestService;

    public EventJoinRequestServiceTests()
    {
        var eventRepository = new InMemoryEventRepository();
        eventRepository.SavedEvents.AddRange(
            [DemoEvents.TechFest(), DemoEvents.ClosedMeetup(), DemoEvents.FinishedWorkshop()]);
        var userRepository = new InMemoryUserRepository();
        userRepository.SavedUsers.AddRange([DemoUsers.Karan(), DemoUsers.PriyaWithoutRoles()]);
        _memberRepository.SavedMembers.Add(
            new EventMember { EventId = TechFestId, UserId = KaranId, Role = EventRole.Coordinator });
        var timeProvider = new FixedTimeProvider();

        _joinRequestService = new EventJoinRequestService(
            new InMemoryEventJoinRequestRepository(eventRepository, userRepository),
            _memberRepository,
            new EventLifecycle(eventRepository, timeProvider),
            timeProvider);
    }

    [Fact]
    public async Task O07_UserAsksToVolunteer_CoordinatorSeesThePendingRequest()
    {
        await _joinRequestService.SubmitJoinRequestAsync(TechFestId, PriyaId, new SubmitEventJoinRequest
        {
            Message = "Happy to help at registration"
        });

        var pending = Assert.Single(await _joinRequestService.GetJoinRequestsAsync(TechFestId, ReviewStatus.Pending));
        Assert.Equal(("Priya Nair", "Tech Fest 2027"), (pending.Requester.Name, pending.EventTitle));
        Assert.Equal("Happy to help at registration", pending.Message);
    }

    [Theory]
    [InlineData(ClosedMeetupId, ErrorCodes.EventClosed)]
    [InlineData(FinishedWorkshopId, ErrorCodes.EventCompleted)]
    public async Task O08_JoiningAClosedOrFinishedEvent_IsRejected(int eventId, string expectedErrorCode)
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _joinRequestService.SubmitJoinRequestAsync(eventId, PriyaId, new SubmitEventJoinRequest()));

        Assert.Equal(expectedErrorCode, exception.ErrorCode);
    }

    [Fact]
    public async Task O08_ExistingMemberAskingToJoin_IsRejected()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _joinRequestService.SubmitJoinRequestAsync(TechFestId, KaranId, new SubmitEventJoinRequest()));

        Assert.Equal(ErrorCodes.AlreadyEventMember, exception.ErrorCode);
    }

    [Fact]
    public async Task O08_SecondRequestForTheSameEventWhilePending_IsRejected()
    {
        await _joinRequestService.SubmitJoinRequestAsync(TechFestId, PriyaId, new SubmitEventJoinRequest());

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _joinRequestService.SubmitJoinRequestAsync(TechFestId, PriyaId, new SubmitEventJoinRequest()));

        Assert.Equal(ErrorCodes.JoinRequestAlreadyPending, exception.ErrorCode);
    }

    [Fact]
    public async Task O10_CoordinatorApproves_UserBecomesVolunteerOnThatEvent()
    {
        var submitted = await _joinRequestService.SubmitJoinRequestAsync(
            TechFestId, PriyaId, new SubmitEventJoinRequest());

        var approved = await _joinRequestService.ApproveJoinRequestAsync(
            submitted.RequestId, KaranId, new ReviewDecisionRequest());

        var membership = _memberRepository.SavedMembers.Single(member => member.UserId == PriyaId);
        Assert.Equal((TechFestId, EventRole.Volunteer), (membership.EventId, membership.Role));
        Assert.Equal(ReviewStatus.Approved, approved.Status);
        var mine = Assert.Single(await _joinRequestService.GetMyJoinRequestsAsync(PriyaId));
        Assert.Equal(ReviewStatus.Approved, mine.Status);
    }

    [Fact]
    public async Task CoordinatorRejects_NoMembershipIsAddedAndNoteIsKept()
    {
        var submitted = await _joinRequestService.SubmitJoinRequestAsync(
            TechFestId, PriyaId, new SubmitEventJoinRequest());

        var rejected = await _joinRequestService.RejectJoinRequestAsync(
            submitted.RequestId, KaranId, new ReviewDecisionRequest { ReviewNote = "All slots are full" });

        Assert.DoesNotContain(_memberRepository.SavedMembers, member => member.UserId == PriyaId);
        Assert.Equal((ReviewStatus.Rejected, "All slots are full"), (rejected.Status, rejected.ReviewNote));
    }

    [Fact]
    public async Task ReviewingAnAlreadyReviewedJoinRequest_IsConflict()
    {
        var submitted = await _joinRequestService.SubmitJoinRequestAsync(
            TechFestId, PriyaId, new SubmitEventJoinRequest());
        await _joinRequestService.ApproveJoinRequestAsync(submitted.RequestId, KaranId, new ReviewDecisionRequest());

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _joinRequestService.RejectJoinRequestAsync(submitted.RequestId, KaranId, new ReviewDecisionRequest()));

        Assert.Equal(ErrorCodes.RequestAlreadyReviewed, exception.ErrorCode);
    }
}
