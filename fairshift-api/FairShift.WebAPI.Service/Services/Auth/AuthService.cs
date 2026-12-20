using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Security;

namespace FairShift.WebAPI.Service.Services.Auth;

internal class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenGenerator _accessTokenGenerator;
    private readonly TimeProvider _timeProvider;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IAccessTokenGenerator accessTokenGenerator,
        TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _accessTokenGenerator = accessTokenGenerator;
        _timeProvider = timeProvider;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);
        if (await _userRepository.EmailExistsAsync(email))
        {
            throw new ConflictException(ResponseMessages.EmailAlreadyRegistered, ErrorCodes.EmailAlreadyRegistered);
        }

        _userRepository.Add(CreateMemberWithoutEventRoles(request, email));
        await _userRepository.SaveChangesAsync();

        return new RegisterResponse(ResponseMessages.RegistrationSuccessful);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.FindWithMembershipsByEmailAsync(NormalizeEmail(request.Email));
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        if (user.AccountStatus == AccountStatus.Inactive)
        {
            throw new AccountInactiveException();
        }

        user.LastLoginAt = UtcNow();
        await _userRepository.SaveChangesAsync();

        var accessToken = _accessTokenGenerator.Generate(user);
        return new LoginResponse(
            accessToken.Value,
            accessToken.ExpiresAt,
            user.Id,
            user.Name,
            user.IsPlatformAdmin,
            ToMembershipResponses(user));
    }

    public async Task<CurrentUserResponse> GetCurrentUserAsync(int userId)
    {
        var user = await _userRepository.FindWithMembershipsByIdAsync(userId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, userId));

        return new CurrentUserResponse(
            user.Id,
            user.Name,
            user.Email,
            user.IsPlatformAdmin,
            user.AccountStatus,
            ToMembershipResponses(user));
    }

    private User CreateMemberWithoutEventRoles(RegisterRequest request, string normalizedEmail) => new()
    {
        Name = request.Name.Trim(),
        Email = normalizedEmail,
        PasswordHash = _passwordHasher.Hash(request.Password),
        IsPlatformAdmin = false,
        AccountStatus = AccountStatus.Active,
        CreatedAt = UtcNow()
    };

    private DateTime UtcNow() => _timeProvider.GetUtcNow().UtcDateTime;

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static List<EventMembershipResponse> ToMembershipResponses(User user) =>
        user.EventMemberships
            .Select(membership => new EventMembershipResponse(
                membership.EventId,
                membership.Event.Title,
                membership.Role))
            .ToList();
}
