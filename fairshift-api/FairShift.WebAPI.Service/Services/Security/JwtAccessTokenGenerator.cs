using System.Text;
using FairShift.WebAPI.Repository.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FairShift.WebAPI.Service.Services.Security;

internal class JwtAccessTokenGenerator : IAccessTokenGenerator
{
    private readonly JwtOptions _jwtOptions;
    private readonly TimeProvider _timeProvider;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public JwtAccessTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
    {
        _jwtOptions = options.Value;
        _timeProvider = timeProvider;
    }

    public AccessToken Generate(User user)
    {
        var issuedAt = _timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(_jwtOptions.ExpiryMinutes);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwtOptions.Issuer,
            Audience = _jwtOptions.Audience,
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expiresAt,
            Claims = BuildClaims(user),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(_tokenHandler.CreateToken(tokenDescriptor), expiresAt);
    }

    private static Dictionary<string, object> BuildClaims(User user)
    {
        return new Dictionary<string, object>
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
}
