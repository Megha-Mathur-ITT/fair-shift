using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class EventProposalConfiguration : IEntityTypeConfiguration<EventProposal>
{
    public void Configure(EntityTypeBuilder<EventProposal> entity)
    {
        entity.ToTable("EventProposal", t =>
        {
            t.HasCheckConstraint("CK_EventProposal_DateOrder", "[EndDate] >= [StartDate]");
            t.HasCheckConstraint(
                "CK_EventProposal_Status",
                EnumSql.AllValues<ReviewStatus>(nameof(EventProposal.Status)));
            t.HasCheckConstraint(
                "CK_EventProposal_MatchingStrategy",
                EnumSql.AllValues<MatchingStrategyType>(nameof(EventProposal.MatchingStrategy)));
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Title).HasMaxLength(160).IsRequired();
        entity.Property(x => x.Venue).HasMaxLength(160).IsRequired();
        entity.Property(x => x.MatchingStrategy).StoreAsString(40);
        entity.Property(x => x.Message).HasMaxLength(500);
        entity.Property(x => x.ReviewNote).HasMaxLength(500);
        entity.Property(x => x.Status).StoreAsString(20);

        entity.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.CreatedEvent)
            .WithMany()
            .HasForeignKey(x => x.CreatedEventId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.Status, x.CreatedAt }).HasDatabaseName("IX_EventProposal_Status_CreatedAt");
        entity.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter(EnumSql.AnyOf(nameof(EventProposal.Status), ReviewStatus.Pending))
            .HasDatabaseName("UX_EventProposal_UserId_Pending");
    }
}
