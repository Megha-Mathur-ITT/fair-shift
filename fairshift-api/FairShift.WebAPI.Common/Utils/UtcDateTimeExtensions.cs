namespace FairShift.WebAPI.Common.Utils;

/// <summary>
/// SQL Server datetime2 does not store DateTimeKind, so UTC audit timestamps come back as Unspecified
/// and would serialize without a "Z" (browsers then read them as local time).
/// Use only for values written from TimeProvider.GetUtcNow(), never for event-local shift times.
/// </summary>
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
