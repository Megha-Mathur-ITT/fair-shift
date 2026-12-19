using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class RuleSettingConfiguration : IEntityTypeConfiguration<RuleSetting>
{
    public void Configure(EntityTypeBuilder<RuleSetting> entity)
    {
        entity.ToTable("RuleSetting");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Key).HasMaxLength(64).IsRequired();
        entity.Property(x => x.Value).HasMaxLength(64).IsRequired();

        entity.HasOne(x => x.UpdatedByUser)
            .WithMany()
            .HasForeignKey(x => x.UpdatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.Key).IsUnique().HasDatabaseName("UQ_RuleSetting_Key");
    }
}
