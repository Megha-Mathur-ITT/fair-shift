using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal class ChangeableShiftFinder : IChangeableShiftFinder
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IEventLifecycle _eventLifecycle;

    public ChangeableShiftFinder(IShiftRepository shiftRepository, IEventLifecycle eventLifecycle)
    {
        _shiftRepository = shiftRepository;
        _eventLifecycle = eventLifecycle;
    }

    public async Task<Shift> GetChangeableAsync(int shiftId)
    {
        var shift = await _shiftRepository.FindByIdAsync(shiftId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.ShiftNotFound, shiftId));

        await _eventLifecycle.RefreshStatusesAsync([shift.Event]);
        _eventLifecycle.EnsureAcceptsChanges(shift.Event);
        if (shift.IsCancelled)
        {
            throw new ConflictException(
                string.Format(ResponseMessages.ShiftCancelled, shift.Title), ErrorCodes.ShiftCancelled);
        }
        return shift;
    }
}
