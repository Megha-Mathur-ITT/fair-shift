using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Reporting;

internal class HoursReportService : IHoursReportService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUserRepository _userRepository;

    public HoursReportService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IEventLifecycle eventLifecycle,
        IShiftRepository shiftRepository,
        IUserRepository userRepository)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _eventLifecycle = eventLifecycle;
        _shiftRepository = shiftRepository;
        _userRepository = userRepository;
    }

    public async Task<HoursReportResponse> GetHoursAsync(int eventId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var @event = await _eventLifecycle.GetCurrentAsync(eventId);
        var volunteers = await _userRepository.GetVolunteersOfEventAsync(eventId);
        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        return HoursMappings.ToHoursReport(@event, volunteers, shifts);
    }
}
