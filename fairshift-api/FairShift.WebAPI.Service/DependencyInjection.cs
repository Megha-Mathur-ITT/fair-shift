using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Security;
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

        return services;
    }
}
