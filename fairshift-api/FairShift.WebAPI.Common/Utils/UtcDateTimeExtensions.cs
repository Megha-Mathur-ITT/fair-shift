namespace FairShift.WebAPI.Common.Utils;

public static class UtcDateTimeExtensions
{
    public static DateTime AsUtc(this DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    public static DateTime? AsUtc(this DateTime? value)
    {
        return value?.AsUtc();
    }
}
