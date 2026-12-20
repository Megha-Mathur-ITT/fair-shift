using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class AvailabilityWindowConfiguration : IEntityTypeConfiguration<AvailabilityWindow>
{
    public void Configure(EntityTypeBuilder<AvailabilityWindow> entity)
    {
        entity.ToTable("AvailabilityWindow", t =>
        {
            t.HasCheckConstraint("CK_Availability_DayOfWeek", "[DayOfWeek] BETWEEN 0 AND 6");
            t.HasCheckConstraint("CK_Availability_TimeOrder", "[EndTime] > [StartTime]");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.DayOfWeek).HasConversion<byte>().HasColumnType("tinyint");
        entity.Property(x => x.StartTime).HasColumnType("time").IsRequired();
        entity.Property(x => x.EndTime).HasColumnType("time").IsRequired();

        entity.HasOne(x => x.User)
            .WithMany(u => u.AvailabilityWindows)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(x => new { x.UserId, x.DayOfWeek }).HasDatabaseName("IX_AvailabilityWindow_UserId_DayOfWeek");
    }
}
