namespace FairShift.WebAPI.Common.Utils;

public static class OptionalTextExtensions
{
    public static string? TrimToNull(this string? text)
    {
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
