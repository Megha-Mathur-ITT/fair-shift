using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Repository;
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

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEventMemberRepository, EventMemberRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IAssignmentRepository, AssignmentRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IRuleSettingRepository, RuleSettingRepository>();
        services.AddScoped<IReactivationRequestRepository, ReactivationRequestRepository>();
        services.AddScoped<IEventProposalRepository, EventProposalRepository>();
        services.AddScoped<IEventJoinRequestRepository, EventJoinRequestRepository>();
        services.AddScoped<IUserSkillRepository, UserSkillRepository>();
        services.AddScoped<IAvailabilityWindowRepository, AvailabilityWindowRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        return services;
    }
}
