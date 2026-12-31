using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Data;

public class FairShiftDbContext : DbContext
{
    public FairShiftDbContext(DbContextOptions<FairShiftDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<ReactivationRequest> ReactivationRequests => Set<ReactivationRequest>();
    public DbSet<EventMember> EventMembers => Set<EventMember>();
    public DbSet<EventProposal> EventProposals => Set<EventProposal>();
    public DbSet<EventJoinRequest> EventJoinRequests => Set<EventJoinRequest>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<AvailabilityWindow> AvailabilityWindows => Set<AvailabilityWindow>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<RuleSetting> RuleSettings => Set<RuleSetting>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FairShiftDbContext).Assembly);
    }
}
