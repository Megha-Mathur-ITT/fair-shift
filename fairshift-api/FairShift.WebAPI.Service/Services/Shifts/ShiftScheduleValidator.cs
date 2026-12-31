using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal static class ShiftScheduleValidator
{
    private const int MinimumHeadcount = 1;

    public static void EnsureValid(SaveShiftRequest request, Event @event)
    {
        var start = request.StartTime!.Value;
        var end = request.EndTime!.Value;

        if (end <= start)
        {
            throw new BusinessRuleException(ResponseMessages.ShiftEndsBeforeStart, ErrorCodes.ShiftTimeInvalid);
        }
        if (!EventDateRange.Of(@event).Contains(start, end))
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.ShiftOutsideEventDates, @event.StartDate, @event.EndDate),
                ErrorCodes.ShiftOutsideEventDates);
        }
        if (request.Headcount < MinimumHeadcount)
        {
            throw new BusinessRuleException(ResponseMessages.ShiftHeadcountTooLow, ErrorCodes.ShiftHeadcountInvalid);
        }
    }
}
