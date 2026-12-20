using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FairShift.WebAPI.Repository.Data.Configurations;

internal static class EnumPropertyExtensions
{
    public static PropertyBuilder<TEnum> StoreAsString<TEnum>(this PropertyBuilder<TEnum> property, int maxLength)
        where TEnum : struct, Enum
        => property.HasConversion<string>().HasMaxLength(maxLength).IsRequired();
}
