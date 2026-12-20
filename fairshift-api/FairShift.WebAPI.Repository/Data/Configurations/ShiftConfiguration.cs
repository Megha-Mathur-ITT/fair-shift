using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> entity)
    {
        entity.ToTable("Shift", t =>
        {
            t.HasCheckConstraint("CK_Shift_TimeOrder", "[EndTime] > [StartTime]");
            t.HasCheckConstraint("CK_Shift_Headcount", "[Headcount] >= 1");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Title).HasMaxLength(160).IsRequired();

        entity.HasOne(x => x.Event)
            .WithMany(e => e.Shifts)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.RequiredSkill)
            .WithMany(s => s.Shifts)
            .HasForeignKey(x => x.RequiredSkillId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.EventId, x.StartTime }).HasDatabaseName("IX_Shift_EventId_StartTime");
        entity.HasIndex(x => x.RequiredSkillId).HasDatabaseName("IX_Shift_RequiredSkillId");
        entity.HasIndex(x => new { x.StartTime, x.EndTime }).HasDatabaseName("IX_Shift_StartTime_EndTime");
    }
}
