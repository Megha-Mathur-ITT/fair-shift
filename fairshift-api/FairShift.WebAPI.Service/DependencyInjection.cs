using FairShift.WebAPI.Service.Services.Security;
using Microsoft.Extensions.DependencyInjection;

namespace FairShift.WebAPI.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddFairShiftServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        return services;
    }
}
