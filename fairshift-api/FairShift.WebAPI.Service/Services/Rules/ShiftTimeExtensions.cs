using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Rules;

internal static class ShiftTimeExtensions
{
    public static TimeSpan Duration(this Shift shift)
    {
        return shift.EndTime - shift.StartTime;
    }

    public static DateOnly StartDay(this Shift shift)
    {
        return DateOnly.FromDateTime(shift.StartTime);
    }

    public static bool HasStartedBy(this Shift shift, DateTime localNow)
    {
        return shift.StartTime <= localNow;
    }

    public static bool Overlaps(this Shift shift, Shift otherShift)
    {
        return shift.StartTime < otherShift.EndTime && otherShift.StartTime < shift.EndTime;
    }

    public static TimeSpan RestBetween(this Shift shift, Shift otherShift)
    {
        return otherShift.EndTime <= shift.StartTime
            ? shift.StartTime - otherShift.EndTime
            : otherShift.StartTime - shift.EndTime;
    }
}
