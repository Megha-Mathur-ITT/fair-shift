using System.Text;
using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Service.Services.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace FairShift.WebAPI.Extensions;

public static class AuthenticationExtensions
{
    private const int MinimumSigningKeyBytes = 32;

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        var jwtOptions = jwtSection.Get<JwtOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{JwtOptions.SectionName}' is missing.");
        EnsureSigningKeyIsStrong(jwtOptions.SigningKey);

        services.Configure<JwtOptions>(jwtSection);

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                    NameClaimType = FairShiftClaimTypes.Name,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddScoped<EventRouteResolver>();
        services.AddScoped<IAuthorizationHandler, ActivePlatformAdminHandler>();
        services.AddScoped<IAuthorizationHandler, EventCoordinatorHandler>();
        services.AddScoped<IAuthorizationHandler, EventVolunteerHandler>();
        services.AddScoped<IAuthorizationHandler, EventViewerHandler>();
        services.AddScoped<IAuthorizationHandler, EventCreatorHandler>();
        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.PlatformAdmin, policy =>
                policy.AddRequirements(new ActivePlatformAdminHandler.Requirement()))
            .AddPolicy(AuthorizationPolicies.EventCoordinator, policy =>
                policy.AddRequirements(new EventCoordinatorHandler.Requirement()))
            .AddPolicy(AuthorizationPolicies.EventVolunteer, policy =>
                policy.AddRequirements(new EventVolunteerHandler.Requirement()))
            .AddPolicy(AuthorizationPolicies.EventViewer, policy =>
                policy.AddRequirements(new EventViewerHandler.Requirement()))
            .AddPolicy(AuthorizationPolicies.EventCreator, policy =>
                policy.AddRequirements(new EventCreatorHandler.Requirement()));

        return services;
    }

    private static void EnsureSigningKeyIsStrong(string signingKey)
    {
        if (Encoding.UTF8.GetByteCount(signingKey) < MinimumSigningKeyBytes)
        {
            throw new InvalidOperationException(
                $"Jwt:SigningKey must be at least {MinimumSigningKeyBytes} bytes for HMAC-SHA256.");
        }
    }
}
