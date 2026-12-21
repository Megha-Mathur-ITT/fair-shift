using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Onboarding;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Onboarding;

public class EventProposalServiceTests
{
    private const int AnitaId = 1;
    private const int PriyaId = 13;

    private readonly InMemoryEventRepository _eventRepository = new();
    private readonly InMemoryEventProposalRepository _proposalRepository;
    private readonly EventProposalService _proposalService;

    public EventProposalServiceTests()
    {
        var userRepository = new InMemoryUserRepository();
        userRepository.SavedUsers.AddRange([DemoUsers.Anita(), DemoUsers.PriyaWithoutRoles()]);
        _proposalRepository = new InMemoryEventProposalRepository(userRepository);
        var timeProvider = new FixedTimeProvider();
        var eventLifecycle = new EventLifecycle(_eventRepository, timeProvider);
        var eventService = new EventService(
            _eventRepository,
            new InMemoryShiftRepository(_eventRepository),
            userRepository,
            eventLifecycle,
            timeProvider);

        _proposalService = new EventProposalService(_proposalRepository, eventService, eventLifecycle, timeProvider);
    }

    [Fact]
    public async Task O01_UserWithoutRoles_SubmitsProposal_ItWaitsForAdminReview()
    {
        var submitted = await _proposalService.SubmitProposalAsync(PriyaId, ValidProposal());

        Assert.Equal(ReviewStatus.Pending, submitted.Status);
        Assert.Equal("Priya Nair", submitted.Requester.Name);
        var pending = await _proposalService.GetProposalsAsync(ReviewStatus.Pending);
        Assert.Equal(submitted.ProposalId, Assert.Single(pending).ProposalId);
        Assert.Empty(_eventRepository.SavedEvents);
    }

    [Fact]
    public async Task O02_SecondProposalWhileOneIsPending_IsRejected()
    {
        await _proposalService.SubmitProposalAsync(PriyaId, ValidProposal());

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _proposalService.SubmitProposalAsync(PriyaId, ValidProposal()));

        Assert.Equal(ErrorCodes.EventProposalAlreadyPending, exception.ErrorCode);
    }

    [Fact]
    public async Task O02_ProposalStartingInThePast_IsRejected()
    {
        var proposal = ValidProposal();
        proposal.StartDate = new DateOnly(2026, 12, 1);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _proposalService.SubmitProposalAsync(PriyaId, proposal));

        Assert.Equal(ResponseMessages.EventStartsInPast, exception.Message);
    }

    [Fact]
    public async Task O03_AdminApproves_EventIsCreatedWithProposerAsCoordinator()
    {
        var submitted = await _proposalService.SubmitProposalAsync(PriyaId, ValidProposal());

        var approved = await _proposalService.ApproveProposalAsync(
            submitted.ProposalId, AnitaId, new ReviewDecisionRequest { ReviewNote = " Welcome aboard " });

        var createdEvent = Assert.Single(_eventRepository.SavedEvents);
        Assert.Equal(("Beach Cleanup", PriyaId), (createdEvent.Title, createdEvent.CreatedByUserId));
        var membership = Assert.Single(createdEvent.Members);
        Assert.Equal((PriyaId, EventRole.Coordinator), (membership.UserId, membership.Role));
        Assert.Equal(ReviewStatus.Approved, approved.Status);
        Assert.Equal(createdEvent.Id, approved.CreatedEventId);
        Assert.Equal("Welcome aboard", approved.ReviewNote);
    }

    [Fact]
    public async Task O04_AdminRejects_NoEventIsCreatedAndUserSeesTheNote()
    {
        var submitted = await _proposalService.SubmitProposalAsync(PriyaId, ValidProposal());

        await _proposalService.RejectProposalAsync(
            submitted.ProposalId, AnitaId, new ReviewDecisionRequest { ReviewNote = "Venue not available" });

        Assert.Empty(_eventRepository.SavedEvents);
        var mine = Assert.Single(await _proposalService.GetMyProposalsAsync(PriyaId));
        Assert.Equal((ReviewStatus.Rejected, "Venue not available"), (mine.Status, mine.ReviewNote));
    }

    [Fact]
    public async Task O05_ReviewingAnAlreadyReviewedProposal_IsConflict()
    {
        var submitted = await _proposalService.SubmitProposalAsync(PriyaId, ValidProposal());
        await _proposalService.RejectProposalAsync(submitted.ProposalId, AnitaId, new ReviewDecisionRequest());

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _proposalService.ApproveProposalAsync(submitted.ProposalId, AnitaId, new ReviewDecisionRequest()));

        Assert.Equal(ErrorCodes.RequestAlreadyReviewed, exception.ErrorCode);
    }

    [Fact]
    public async Task O06_ApprovingAProposalWhoseStartDateHasPassed_IsRejectedAndStaysPending()
    {
        var staleProposal = new EventProposal
        {
            Id = 1,
            UserId = PriyaId,
            User = DemoUsers.PriyaWithoutRoles(),
            Title = "Old Idea",
            Venue = "Hall",
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 2),
            Status = ReviewStatus.Pending
        };
        _proposalRepository.SavedProposals.Add(staleProposal);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _proposalService.ApproveProposalAsync(staleProposal.Id, AnitaId, new ReviewDecisionRequest()));

        Assert.Equal(ReviewStatus.Pending, staleProposal.Status);
        Assert.Empty(_eventRepository.SavedEvents);
    }

    private static SubmitEventProposalRequest ValidProposal() => new()
    {
        Title = "Beach Cleanup",
        Venue = "Juhu Beach",
        StartDate = new DateOnly(2027, 2, 6),
        EndDate = new DateOnly(2027, 2, 6),
        MatchingStrategy = MatchingStrategyType.LeastLoaded,
        Message = "I run the college green club."
    };
}
