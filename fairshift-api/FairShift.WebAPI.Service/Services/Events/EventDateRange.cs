using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Events;

internal readonly record struct EventDateRange(DateOnly FirstDay, DateOnly LastDay)
{
    public static EventDateRange Of(Event @event) => new(@event.StartDate, @event.EndDate);

    public static EventDateRange Between(DateOnly firstDay, DateOnly lastDay)
    {
        if (lastDay < firstDay)
        {
            throw new BusinessRuleException(ResponseMessages.EventEndsBeforeStart, ErrorCodes.EventDatesInvalid);
        }
        return new EventDateRange(firstDay, lastDay);
    }

    public void EnsureStartsOnOrAfter(DateOnly today)
    {
        if (FirstDay < today)
        {
            throw new BusinessRuleException(ResponseMessages.EventStartsInPast, ErrorCodes.EventDatesInvalid);
        }
    }

    /// <summary>A shift may end exactly at midnight after the last day.</summary>
    public bool Contains(DateTime start, DateTime end)
    {
        return start >= FirstDay.ToDateTime(TimeOnly.MinValue)
            && end <= LastDay.AddDays(1).ToDateTime(TimeOnly.MinValue);
    }
}
