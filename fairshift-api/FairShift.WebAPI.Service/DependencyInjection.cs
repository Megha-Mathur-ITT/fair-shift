using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Reactivation;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Service.Services.Security;
using FairShift.WebAPI.Service.Services.Skills;
using FairShift.WebAPI.Service.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace FairShift.WebAPI.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddFairShiftServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserAdministrationService, UserAdministrationService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IEventMembershipService, EventMembershipService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IRuleSettingsService, RuleSettingsService>();
        services.AddScoped<IReactivationService, ReactivationService>();

        return services;
    }
}
