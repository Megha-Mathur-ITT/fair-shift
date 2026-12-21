using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Reactivation;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class ReactivationServiceTests
{
    private const int AnitaId = 1;

    private readonly InMemoryUserRepository _userRepository = new();
    private readonly InMemoryReactivationRequestRepository _requestRepository;
    private readonly ReactivationService _reactivationService;
    private readonly AuthService _authService;
    private readonly User _inactive = DemoUsers.Inactive();

    public ReactivationServiceTests()
    {
        _userRepository.SavedUsers.AddRange([DemoUsers.Anita(), DemoUsers.Rahul(), _inactive]);
        _requestRepository = new InMemoryReactivationRequestRepository(_userRepository);
        var passwordHasher = new PlainTextPasswordHasher();
        var timeProvider = new FixedTimeProvider();
        _reactivationService = new ReactivationService(
            _requestRepository,
            _userRepository,
            passwordHasher,
            timeProvider);
        _authService = new AuthService(_userRepository, passwordHasher, new StubAccessTokenGenerator(), timeProvider);
    }

    [Fact]
    public async Task S55_InactiveUserSubmitsRequest_ItWaitsForAdmin()
    {
        await _reactivationService.SubmitReactivationRequestAsync(RequestFrom(_inactive.Email, "Back for Tech Fest"));

        var pending = Assert.Single(
            await _reactivationService.GetReactivationRequestsAsync(ReactivationRequestStatus.Pending));
        Assert.Equal(_inactive.Id, pending.UserId);
        Assert.Equal("Back for Tech Fest", pending.Message);
        Assert.Equal(AccountStatus.Inactive, _inactive.AccountStatus);
    }

    [Fact]
    public async Task S55_AdminApproves_AccountIsActiveAndUserCanLogIn()
    {
        var requestId = await SubmitForInactiveUserAsync();

        var approved = await _reactivationService.ApproveReactivationRequestAsync(
            requestId,
            AnitaId,
            new ReviewReactivationRequest());

        Assert.Equal(ReactivationRequestStatus.Approved, approved.Status);
        Assert.Equal(AnitaId, _requestRepository.SavedRequests.Single().ReviewedByUserId);
        var login = await _authService.LoginAsync(
            new LoginRequest { Email = _inactive.Email, Password = DemoUsers.Password });
        Assert.Equal(_inactive.Id, login.UserId);
    }

    [Fact]
    public async Task AdminRejects_UserStaysInactive()
    {
        var requestId = await SubmitForInactiveUserAsync();

        var rejected = await _reactivationService.RejectReactivationRequestAsync(
            requestId, AnitaId, new ReviewReactivationRequest { AdminNote = "Not this season" });

        Assert.Equal(ReactivationRequestStatus.Rejected, rejected.Status);
        Assert.Equal("Not this season", rejected.AdminNote);
        Assert.Equal(AccountStatus.Inactive, _inactive.AccountStatus);
    }

    [Fact]
    public async Task WrongPassword_IsRejectedWithoutCreatingARequest()
    {
        var request = RequestFrom(_inactive.Email);
        request.Password = "WrongPassword1";

        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _reactivationService.SubmitReactivationRequestAsync(request));
        Assert.Empty(_requestRepository.SavedRequests);
    }

    [Fact]
    public async Task ActiveUser_IsToldToLogInInstead()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _reactivationService.SubmitReactivationRequestAsync(RequestFrom("rahul@fairshift.demo")));

        Assert.Equal(ErrorCodes.AccountAlreadyActive, exception.ErrorCode);
    }

    [Fact]
    public async Task SecondRequestWhileOneIsPending_IsRejected()
    {
        await SubmitForInactiveUserAsync();

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _reactivationService.SubmitReactivationRequestAsync(RequestFrom(_inactive.Email)));

        Assert.Equal(ErrorCodes.ReactivationAlreadyPending, exception.ErrorCode);
    }

    [Fact]
    public async Task ReviewingAnAlreadyReviewedRequest_IsRejected()
    {
        var requestId = await SubmitForInactiveUserAsync();
        await _reactivationService.RejectReactivationRequestAsync(requestId, AnitaId, new ReviewReactivationRequest());

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _reactivationService.ApproveReactivationRequestAsync(
                requestId,
                AnitaId,
                new ReviewReactivationRequest()));

        Assert.Equal(ErrorCodes.ReactivationAlreadyReviewed, exception.ErrorCode);
        Assert.Equal(AccountStatus.Inactive, _inactive.AccountStatus);
    }

    private async Task<int> SubmitForInactiveUserAsync()
    {
        await _reactivationService.SubmitReactivationRequestAsync(RequestFrom(_inactive.Email));
        return _requestRepository.SavedRequests.Single().Id;
    }

    private static SubmitReactivationRequest RequestFrom(string email, string? message = null) => new()
    {
        Email = email,
        Password = DemoUsers.Password,
        Message = message
    };
}
