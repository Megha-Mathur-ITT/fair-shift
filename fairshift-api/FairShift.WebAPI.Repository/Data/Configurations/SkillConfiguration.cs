using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> entity)
    {
        entity.ToTable("Skill");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Name).HasMaxLength(80).IsRequired();
        entity.Property(x => x.Code).HasMaxLength(40).IsRequired();

        entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("UQ_Skill_Code");
        entity.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UQ_Skill_Name");
    }
}
