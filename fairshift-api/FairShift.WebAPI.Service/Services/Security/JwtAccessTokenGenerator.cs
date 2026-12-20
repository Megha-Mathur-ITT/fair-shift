using System.Text;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FairShift.WebAPI.Service.Services.Security;

internal class JwtAccessTokenGenerator : IAccessTokenGenerator
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public JwtAccessTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public AccessToken Generate(User user)
    {
        var issuedAt = _timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(_options.ExpiryMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expiresAt,
            Claims = BuildClaims(user),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(_tokenHandler.CreateToken(descriptor), expiresAt);
    }

    private static Dictionary<string, object> BuildClaims(User user) => new()
    {
        [FairShiftClaimTypes.UserId] = user.Id.ToString(),
        [FairShiftClaimTypes.Name] = user.Name,
        [FairShiftClaimTypes.Email] = user.Email,
        [FairShiftClaimTypes.IsPlatformAdmin] = user.IsPlatformAdmin,
        [FairShiftClaimTypes.EventMemberships] = user.EventMemberships
            .Select(membership => new Dictionary<string, object>
            {
                ["eventId"] = membership.EventId,
                ["role"] = membership.Role.ToString()
            })
            .ToList<object>()
    };
}
