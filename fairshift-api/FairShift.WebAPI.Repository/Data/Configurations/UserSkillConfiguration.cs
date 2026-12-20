using FairShift.WebAPI.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
{
    public void Configure(EntityTypeBuilder<UserSkill> entity)
    {
        entity.ToTable("UserSkill");
        entity.HasKey(x => new { x.UserId, x.SkillId });

        entity.HasOne(x => x.User)
            .WithMany(u => u.UserSkills)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Skill)
            .WithMany(s => s.UserSkills)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.SkillId).HasDatabaseName("IX_UserSkill_SkillId");
    }
}
