using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.Onboarding;
using FairShift.WebAPI.Service.Services.Reporting;
using FairShift.WebAPI.Service.Services.Reactivation;
using FairShift.WebAPI.Service.Services.Rules;
using FairShift.WebAPI.Service.Services.RuleSettings;
using FairShift.WebAPI.Service.Services.Security;
using FairShift.WebAPI.Service.Services.Shifts;
using FairShift.WebAPI.Service.Services.Skills;
using FairShift.WebAPI.Service.Services.Strategies;
using FairShift.WebAPI.Service.Services.Users;
using FairShift.WebAPI.Service.Services.Volunteers;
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
        services.AddScoped<IEventLifecycle, EventLifecycle>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IShiftService, ShiftService>();
        services.AddScoped<IAssignmentConflictFinder, AssignmentConflictFinder>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IRuleSettingsService, RuleSettingsService>();
        services.AddScoped<IReactivationService, ReactivationService>();
        services.AddScoped<IUserSkillService, UserSkillService>();
        services.AddScoped<IEventProposalService, EventProposalService>();
        services.AddScoped<IEventJoinRequestService, EventJoinRequestService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IOpenShiftService, OpenShiftService>();
        services.AddScoped<IMyShiftsService, MyShiftsService>();
        services.AddScoped<IChangeableShiftFinder, ChangeableShiftFinder>();
        services.AddAssignmentRules();
        services.AddAssignments();
        services.AddNotificationsAndAudit();
        services.AddReporting();

        return services;
    }

    private static void AddAssignments(this IServiceCollection services)
    {
        services.AddScoped<IAssignmentEligibilityChecker, AssignmentEligibilityChecker>();
        services.AddScoped<IAssignmentNotifier, AssignmentNotifier>();
        services.AddScoped<IPendingAssignmentExpiry, PendingAssignmentExpiry>();
        services.AddScoped<IPendingAssignmentWriter, PendingAssignmentWriter>();
        services.AddScoped<IAssignmentService, AssignmentService>();
        services.AddScoped<IAssignmentCandidateService, AssignmentCandidateService>();
        services.AddScoped<IAutoAssignService, AutoAssignService>();
        services.AddSingleton<IMatchingStrategy, LeastLoadedStrategy>();
        services.AddSingleton<IMatchingStrategy, SkillPriorityStrategy>();
        services.AddSingleton<IMatchingStrategy, FairnessBalancedStrategy>();
        services.AddSingleton<IMatchingStrategyFactory, MatchingStrategyFactory>();
    }

    private static void AddNotificationsAndAudit(this IServiceCollection services)
    {
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationInboxService, NotificationInboxService>();
        services.AddScoped<IUnderstaffedAlertService, UnderstaffedAlertService>();
        services.AddScoped<IShiftReminderService, ShiftReminderService>();
        services.AddScoped<IAuditTrail, AuditTrail>();
        services.AddScoped<IAuditLogService, AuditLogService>();
    }

    private static void AddReporting(this IServiceCollection services)
    {
        services.AddScoped<ICoverageService, CoverageService>();
        services.AddScoped<IHoursReportService, HoursReportService>();
        services.AddScoped<ICrossEventReportService, CrossEventReportService>();
    }

    private static void AddAssignmentRules(this IServiceCollection services)
    {
        services.AddSingleton<IShiftRule, NoOverlapRule>();
        services.AddSingleton<IShiftRule, MaxHoursPerDayRule>();
        services.AddSingleton<IShiftRule, MinRestGapRule>();
        services.AddSingleton<IShiftRule, RequiredSkillRule>();
        services.AddSingleton<IShiftRule, ShiftCapacityRule>();
        services.AddSingleton<IShiftRule, AvailabilityRule>();
        services.AddSingleton<IRuleEngine, RuleEngine>();
        services.AddScoped<IProposedAssignmentBuilder, ProposedAssignmentBuilder>();
    }
}
