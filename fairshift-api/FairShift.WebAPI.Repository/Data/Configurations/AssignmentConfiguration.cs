using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> entity)
    {
        entity.ToTable("Assignment", t => t.HasCheckConstraint(
            "CK_Assignment_Status",
            EnumSql.AllValues<AssignmentStatus>(nameof(Assignment.Status))));
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Status).StoreAsString(20);

        entity.HasOne(x => x.Shift)
            .WithMany(s => s.Assignments)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Volunteer)
            .WithMany(u => u.AssignmentsAsVolunteer)
            .HasForeignKey(x => x.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.AssignedByUser)
            .WithMany()
            .HasForeignKey(x => x.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.ShiftId, x.VolunteerId })
            .IsUnique()
            .HasFilter(EnumSql.AnyOf(nameof(Assignment.Status), AssignmentStatus.Pending, AssignmentStatus.Confirmed))
            .HasDatabaseName("UX_Assignment_Shift_Volunteer_Active");
        entity.HasIndex(x => new { x.VolunteerId, x.Status }).HasDatabaseName("IX_Assignment_VolunteerId_Status");
        entity.HasIndex(x => new { x.ShiftId, x.Status }).HasDatabaseName("IX_Assignment_ShiftId_Status");
        entity.HasIndex(x => new { x.Status, x.ResponseDeadline }).HasDatabaseName("IX_Assignment_Status_ResponseDeadline");
    }
}
