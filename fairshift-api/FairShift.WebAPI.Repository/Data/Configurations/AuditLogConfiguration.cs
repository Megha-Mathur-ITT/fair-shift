using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> entity)
    {
        entity.ToTable("AuditLog");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Action).HasMaxLength(64).IsRequired();
        entity.Property(x => x.EntityType).HasMaxLength(40).IsRequired();
        entity.Property(x => x.EntityId).HasMaxLength(64).IsRequired();
        entity.Property(x => x.Details).HasColumnType("nvarchar(max)");

        entity.HasOne(x => x.ActorUser)
            .WithMany()
            .HasForeignKey(x => x.ActorUserId)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(x => x.CreatedAt).HasDatabaseName("IX_AuditLog_CreatedAt");
        entity.HasIndex(x => new { x.EntityType, x.EntityId }).HasDatabaseName("IX_AuditLog_EntityType_EntityId");
        entity.HasIndex(x => new { x.ActorUserId, x.CreatedAt }).HasDatabaseName("IX_AuditLog_ActorUserId_CreatedAt");
    }
}
