using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class EventMemberConfiguration : IEntityTypeConfiguration<EventMember>
{
    public void Configure(EntityTypeBuilder<EventMember> entity)
    {
        entity.ToTable("EventMember", t => t.HasCheckConstraint(
            "CK_EventMember_Role",
            EnumSql.AllValues<EventRole>(nameof(EventMember.Role))));
        entity.HasKey(x => new { x.EventId, x.UserId });

        entity.Property(x => x.Role).StoreAsString(20);

        entity.HasOne(x => x.Event)
            .WithMany(e => e.Members)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.User)
            .WithMany(u => u.EventMemberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.UserId).HasDatabaseName("IX_EventMember_UserId");
        entity.HasIndex(x => new { x.EventId, x.Role }).HasDatabaseName("IX_EventMember_EventId_Role");
    }
}
