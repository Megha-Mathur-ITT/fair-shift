namespace FairShift.WebAPI.Repository.Data.Configurations;

internal static class EnumSql
{
    public static string AllValues<TEnum>(string columnName) where TEnum : struct, Enum
        => AnyOf(columnName, Enum.GetValues<TEnum>());

    public static string AnyOf<TEnum>(string columnName, params TEnum[] values) where TEnum : struct, Enum
    {
        var quotedValues = string.Join(", ", values.Select(value => $"N'{value}'"));
        return $"[{columnName}] IN ({quotedValues})";
    }
}
