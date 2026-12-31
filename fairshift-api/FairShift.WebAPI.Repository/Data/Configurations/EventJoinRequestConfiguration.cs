using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class EventJoinRequestConfiguration : IEntityTypeConfiguration<EventJoinRequest>
{
    public void Configure(EntityTypeBuilder<EventJoinRequest> entity)
    {
        entity.ToTable("EventJoinRequest", t => t.HasCheckConstraint(
            "CK_EventJoinRequest_Status",
            EnumSql.AllValues<ReviewStatus>(nameof(EventJoinRequest.Status))));
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Message).HasMaxLength(500);
        entity.Property(x => x.ReviewNote).HasMaxLength(500);
        entity.Property(x => x.Status).StoreAsString(20);

        entity.HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.EventId, x.Status }).HasDatabaseName("IX_EventJoinRequest_EventId_Status");
        entity.HasIndex(x => new { x.EventId, x.UserId })
            .IsUnique()
            .HasFilter(EnumSql.AnyOf(nameof(EventJoinRequest.Status), ReviewStatus.Pending))
            .HasDatabaseName("UX_EventJoinRequest_EventId_UserId_Pending");
        entity.HasIndex(x => x.UserId).HasDatabaseName("IX_EventJoinRequest_UserId");
    }
}
