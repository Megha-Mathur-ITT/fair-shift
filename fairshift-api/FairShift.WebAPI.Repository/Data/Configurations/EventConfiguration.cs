using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> entity)
    {
        entity.ToTable("Event", t =>
        {
            t.HasCheckConstraint("CK_Event_DateOrder", "[EndDate] >= [StartDate]");
            t.HasCheckConstraint(
                "CK_Event_Status",
                EnumSql.AllValues<EventStatus>(nameof(Event.Status)));
            t.HasCheckConstraint(
                "CK_Event_MatchingStrategy",
                EnumSql.AllValues<MatchingStrategyType>(nameof(Event.MatchingStrategy)));
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Title).HasMaxLength(160).IsRequired();
        entity.Property(x => x.Venue).HasMaxLength(160).IsRequired();
        entity.Property(x => x.MatchingStrategy).StoreAsString(40);
        entity.Property(x => x.Status).StoreAsString(20);

        entity.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.Status, x.StartDate }).HasDatabaseName("IX_Event_Status_StartDate");
        entity.HasIndex(x => x.CreatedByUserId).HasDatabaseName("IX_Event_CreatedByUserId");
    }
}
