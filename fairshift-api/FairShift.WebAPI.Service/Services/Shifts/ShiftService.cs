using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal class ShiftService : IShiftService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ISkillRepository _skillRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IAssignmentConflictFinder _conflictFinder;
    private readonly TimeProvider _timeProvider;

    public ShiftService(
        IShiftRepository shiftRepository,
        ISkillRepository skillRepository,
        IEventLifecycle eventLifecycle,
        IAssignmentConflictFinder conflictFinder,
        TimeProvider timeProvider)
    {
        _shiftRepository = shiftRepository;
        _skillRepository = skillRepository;
        _eventLifecycle = eventLifecycle;
        _conflictFinder = conflictFinder;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<ShiftResponse>> GetShiftsAsync(int eventId)
    {
        await _eventLifecycle.GetCurrentAsync(eventId);
        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        return shifts.Select(ShiftMappings.ToResponse).ToList();
    }

    public async Task<ShiftResponse> CreateShiftAsync(int eventId, SaveShiftRequest request)
    {
        var @event = await _eventLifecycle.GetChangeableAsync(eventId);
        ShiftScheduleValidator.EnsureValid(request, @event);

        var shift = new Shift { EventId = eventId, CreatedAt = UtcNow() };
        await ApplyDetailsAsync(shift, request);

        _shiftRepository.Add(shift);
        await _shiftRepository.SaveChangesAsync();
        return ShiftMappings.ToResponse(shift);
    }

    public async Task<ShiftUpdateResponse> UpdateShiftAsync(int shiftId, SaveShiftRequest request)
    {
        var shift = await GetChangeableShiftAsync(shiftId);
        ShiftScheduleValidator.EnsureValid(request, shift.Event);

        await ApplyDetailsAsync(shift, request);
        shift.UpdatedAt = UtcNow();
        await _shiftRepository.SaveChangesAsync();

        var conflicts = await _conflictFinder.FindConflictsAsync(shift);
        return new ShiftUpdateResponse(ShiftMappings.ToResponse(shift), conflicts);
    }

    public async Task CancelShiftAsync(int shiftId)
    {
        var shift = await GetChangeableShiftAsync(shiftId);
        EnsureNotStarted(shift);

        var now = UtcNow();
        shift.IsCancelled = true;
        shift.UpdatedAt = now;
        foreach (var assignment in shift.Assignments.Where(assignment => assignment.Status.HoldsSlot()))
        {
            assignment.Status = AssignmentStatus.Removed;
            assignment.UpdatedAt = now;
        }
        await _shiftRepository.SaveChangesAsync();
    }

    private async Task<Shift> GetChangeableShiftAsync(int shiftId)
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

    private void EnsureNotStarted(Shift shift)
    {
        if (shift.StartTime <= _timeProvider.GetLocalNow().DateTime)
        {
            throw new ConflictException(
                string.Format(ResponseMessages.ShiftAlreadyStarted, shift.Title), ErrorCodes.ShiftAlreadyStarted);
        }
    }

    private async Task ApplyDetailsAsync(Shift shift, SaveShiftRequest request)
    {
        shift.RequiredSkill = await FindUsableSkillAsync(request.RequiredSkillId, shift.RequiredSkillId);
        shift.RequiredSkillId = shift.RequiredSkill?.Id;
        shift.Title = request.Title.Trim();
        shift.StartTime = AsWallClock(request.StartTime!.Value);
        shift.EndTime = AsWallClock(request.EndTime!.Value);
        shift.Headcount = request.Headcount!.Value;
    }

    /// <summary>A retired skill may stay on a shift that already has it, but cannot be newly chosen.</summary>
    private async Task<Skill?> FindUsableSkillAsync(int? requestedSkillId, int? currentSkillId)
    {
        if (requestedSkillId is not { } skillId)
        {
            return null;
        }

        var skill = await _skillRepository.FindByIdAsync(skillId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.SkillNotFound, skillId));
        if (!skill.IsActive && skill.Id != currentSkillId)
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.SkillRetired, skill.Name), ErrorCodes.SkillRetired);
        }
        return skill;
    }

    private static DateTime AsWallClock(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
    }

    private DateTime UtcNow()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
