using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("User", t => t.HasCheckConstraint(
            "CK_User_AccountStatus",
            EnumSql.AllValues<AccountStatus>(nameof(User.AccountStatus))));
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
        entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
        entity.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
        entity.Property(x => x.AccountStatus).StoreAsString(20);
        entity.Property(x => x.CreatedAt).IsRequired();

        entity.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UQ_User_Email");
        entity.HasIndex(x => x.AccountStatus).HasDatabaseName("IX_User_AccountStatus");
        entity.HasIndex(x => x.IsPlatformAdmin).HasDatabaseName("IX_User_IsPlatformAdmin");
    }
}
