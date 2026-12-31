using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Volunteers;

internal static class AvailabilityWindowValidator
{
    public static void EnsureValid(IReadOnlyCollection<AvailabilityWindow> windows)
    {
        var backwardsWindow = windows.FirstOrDefault(window => window.EndTime <= window.StartTime);
        if (backwardsWindow is not null)
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.AvailabilityEndsBeforeStart, backwardsWindow.DayOfWeek),
                ErrorCodes.AvailabilityInvalid);
        }

        var dayWithOverlap = windows.GroupBy(window => window.DayOfWeek).FirstOrDefault(HasOverlap);
        if (dayWithOverlap is not null)
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.AvailabilityWindowsOverlap, dayWithOverlap.Key),
                ErrorCodes.AvailabilityInvalid);
        }
    }

    private static bool HasOverlap(IEnumerable<AvailabilityWindow> windowsOnOneDay)
    {
        var ordered = windowsOnOneDay.OrderBy(window => window.StartTime).ToList();
        return ordered.Zip(ordered.Skip(1)).Any(pair => pair.Second.StartTime < pair.First.EndTime);
    }
}
