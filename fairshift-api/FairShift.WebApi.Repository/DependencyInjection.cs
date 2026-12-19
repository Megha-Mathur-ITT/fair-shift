using FairShift.WebAPI.Repository.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FairShift.WebAPI.Repository;

public static class DependencyInjection
{
    public static IServiceCollection AddFairShiftDb(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("FairShiftDb")
            ?? throw new InvalidOperationException("Connection string 'FairShiftDb' is missing.");

        services.AddDbContext<FairShiftDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
