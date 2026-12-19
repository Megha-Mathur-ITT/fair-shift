using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class ReactivationRequestConfiguration : IEntityTypeConfiguration<ReactivationRequest>
{
    public void Configure(EntityTypeBuilder<ReactivationRequest> entity)
    {
        entity.ToTable("ReactivationRequest", t => t.HasCheckConstraint(
            "CK_ReactivationRequest_Status",
            EnumSql.AllValues<ReactivationRequestStatus>(nameof(ReactivationRequest.Status))));
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Message).HasMaxLength(500);
        entity.Property(x => x.AdminNote).HasMaxLength(500);
        entity.Property(x => x.Status).StoreAsString(20);

        entity.HasOne(x => x.User)
            .WithMany(u => u.ReactivationRequests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.Status, x.CreatedAt }).HasDatabaseName("IX_ReactivationRequest_Status_CreatedAt");
        entity.HasIndex(x => x.UserId).HasDatabaseName("IX_ReactivationRequest_UserId");
    }
}
