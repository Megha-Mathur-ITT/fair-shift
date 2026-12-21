using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Security;

namespace FairShift.WebAPI.Service.Services.Reactivation;

internal class ReactivationService : IReactivationService
{
    private readonly IReactivationRequestRepository _reactivationRequestRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _timeProvider;

    public ReactivationService(
        IReactivationRequestRepository reactivationRequestRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        TimeProvider timeProvider)
    {
        _reactivationRequestRepository = reactivationRequestRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _timeProvider = timeProvider;
    }

    public async Task<ReactivationSubmittedResponse> SubmitReactivationRequestAsync(SubmitReactivationRequest request)
    {
        var user = await GetUserByCredentialsAsync(request.Email, request.Password);
        if (user.AccountStatus == AccountStatus.Active)
        {
            throw new ConflictException(ResponseMessages.AccountAlreadyActive, ErrorCodes.AccountAlreadyActive);
        }
        if (await _reactivationRequestRepository.HasPendingRequestForUserAsync(user.Id))
        {
            throw new ConflictException(
                ResponseMessages.ReactivationAlreadyPending,
                ErrorCodes.ReactivationAlreadyPending);
        }

        _reactivationRequestRepository.Add(new ReactivationRequest
        {
            UserId = user.Id,
            Message = string.IsNullOrWhiteSpace(request.Message) ? null : request.Message.Trim(),
            Status = ReactivationRequestStatus.Pending,
            CreatedAt = UtcNow()
        });
        await _reactivationRequestRepository.SaveChangesAsync();

        return new ReactivationSubmittedResponse(ResponseMessages.ReactivationRequestSubmitted);
    }

    public async Task<IReadOnlyList<ReactivationRequestResponse>> GetReactivationRequestsAsync(
        ReactivationRequestStatus status)
    {
        var reactivationRequests = await _reactivationRequestRepository.GetByStatusWithUsersAsync(status);
        return reactivationRequests.Select(ToResponse).ToList();
    }

    public async Task<ReactivationRequestResponse> ApproveReactivationRequestAsync(
        int requestId,
        int adminUserId,
        ReviewReactivationRequest review)
    {
        var reactivationRequest = await GetPendingReactivationRequestAsync(requestId);
        reactivationRequest.Status = ReactivationRequestStatus.Approved;
        reactivationRequest.User.AccountStatus = AccountStatus.Active;
        reactivationRequest.User.UpdatedAt = UtcNow();
        return await SaveReviewAsync(reactivationRequest, adminUserId, review);
    }

    public async Task<ReactivationRequestResponse> RejectReactivationRequestAsync(
        int requestId,
        int adminUserId,
        ReviewReactivationRequest review)
    {
        var reactivationRequest = await GetPendingReactivationRequestAsync(requestId);
        reactivationRequest.Status = ReactivationRequestStatus.Rejected;
        return await SaveReviewAsync(reactivationRequest, adminUserId, review);
    }

    private async Task<User> GetUserByCredentialsAsync(string email, string password)
    {
        var user = await _userRepository.FindWithMembershipsByEmailAsync(EmailNormalizer.Normalize(email));
        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        return user;
    }

    private async Task<ReactivationRequest> GetPendingReactivationRequestAsync(int requestId)
    {
        var reactivationRequest = await _reactivationRequestRepository.FindWithUserByIdAsync(requestId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.ReactivationRequestNotFound, requestId));

        if (reactivationRequest.Status != ReactivationRequestStatus.Pending)
        {
            var outcome = reactivationRequest.Status.ToString().ToLowerInvariant();
            throw new ConflictException(
                string.Format(ResponseMessages.ReactivationAlreadyReviewed, requestId, outcome),
                ErrorCodes.ReactivationAlreadyReviewed);
        }

        return reactivationRequest;
    }

    private async Task<ReactivationRequestResponse> SaveReviewAsync(
        ReactivationRequest reactivationRequest,
        int adminUserId,
        ReviewReactivationRequest review)
    {
        reactivationRequest.ReviewedByUserId = adminUserId;
        reactivationRequest.ReviewedAt = UtcNow();
        reactivationRequest.AdminNote = string.IsNullOrWhiteSpace(review.AdminNote) ? null : review.AdminNote.Trim();
        await _reactivationRequestRepository.SaveChangesAsync();
        return ToResponse(reactivationRequest);
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }

    private static ReactivationRequestResponse ToResponse(ReactivationRequest reactivationRequest)
    {
        return new ReactivationRequestResponse(
            reactivationRequest.Id,
            reactivationRequest.UserId,
            reactivationRequest.User.Name,
            reactivationRequest.User.Email,
            reactivationRequest.Message,
            reactivationRequest.Status,
            reactivationRequest.CreatedAt.AsUtc(),
            reactivationRequest.ReviewedAt.AsUtc(),
            reactivationRequest.AdminNote);
    }
}
