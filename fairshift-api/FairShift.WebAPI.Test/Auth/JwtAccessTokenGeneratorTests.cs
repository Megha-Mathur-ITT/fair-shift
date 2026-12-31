using System.Text.Json;
using FairShift.WebAPI.Service.Services.Security;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FairShift.WebAPI.Test.Auth;

public class JwtAccessTokenGeneratorTests
{
    private readonly JwtAccessTokenGenerator _generator = new(
        Options.Create(new JwtOptions
        {
            Issuer = "FairShift.WebAPI",
            Audience = "FairShift.Frontend",
            SigningKey = "test-signing-key-that-is-long-enough-123",
            ExpiryMinutes = 60
        }),
        new FixedTimeProvider());

    [Fact]
    public void S04_Token_CarriesPlatformAdminFlagAndEventMemberships()
    {
        var token = new JsonWebToken(_generator.Generate(DemoUsers.Karan()).Value);

        Assert.Equal("10", token.Subject);
        Assert.False(token.GetPayloadValue<bool>(FairShiftClaimTypes.IsPlatformAdmin));
        var memberships = JsonDocument.Parse(Base64UrlEncoder.Decode(token.EncodedPayload))
            .RootElement.GetProperty(FairShiftClaimTypes.EventMemberships);
        var membership = Assert.Single(memberships.EnumerateArray());
        Assert.Equal(1, membership.GetProperty("eventId").GetInt32());
        Assert.Equal("Coordinator", membership.GetProperty("role").GetString());
    }

    [Fact]
    public void Token_ExpiresAfterConfiguredMinutes()
    {
        var accessToken = _generator.Generate(DemoUsers.Rahul());

        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime.AddMinutes(60), accessToken.ExpiresAt);
    }
}
