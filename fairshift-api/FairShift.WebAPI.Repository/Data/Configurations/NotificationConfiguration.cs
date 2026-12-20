using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> entity)
    {
        entity.ToTable("Notification", t => t.HasCheckConstraint(
            "CK_Notification_Type",
            EnumSql.AllValues<NotificationType>(nameof(Notification.Type))));
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Type).StoreAsString(40);
        entity.Property(x => x.Title).HasMaxLength(160).IsRequired();
        entity.Property(x => x.Body).HasMaxLength(1000).IsRequired();
        entity.Property(x => x.RelatedEntityType).HasMaxLength(40);

        entity.HasOne(x => x.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt })
            .HasDatabaseName("IX_Notification_UserId_IsRead_CreatedAt");
    }
}
