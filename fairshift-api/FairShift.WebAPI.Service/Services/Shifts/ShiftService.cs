using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal class ShiftService : IShiftService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ISkillRepository _skillRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly IChangeableShiftFinder _changeableShiftFinder;
    private readonly IAssignmentConflictFinder _conflictFinder;
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly TimeProvider _timeProvider;

    public ShiftService(
        IShiftRepository shiftRepository,
        ISkillRepository skillRepository,
        IEventLifecycle eventLifecycle,
        IChangeableShiftFinder changeableShiftFinder,
        IAssignmentConflictFinder conflictFinder,
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        TimeProvider timeProvider)
    {
        _shiftRepository = shiftRepository;
        _skillRepository = skillRepository;
        _eventLifecycle = eventLifecycle;
        _changeableShiftFinder = changeableShiftFinder;
        _conflictFinder = conflictFinder;
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<ShiftResponse>> GetShiftsAsync(int eventId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        await _eventLifecycle.GetCurrentAsync(eventId);
        var shifts = await _shiftRepository.GetByEventAsync(eventId);
        return shifts.Select(ShiftMappings.ToResponse).ToList();
    }

    public async Task<ShiftDetailResponse> GetShiftAsync(int shiftId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var shift = await _shiftRepository.FindByIdAsync(shiftId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.ShiftNotFound, shiftId));
        await _eventLifecycle.RefreshStatusesAsync([shift.Event]);

        var activeAssignments = shift.Assignments
            .Where(assignment => assignment.Status.HoldsSlot())
            .OrderBy(assignment => assignment.Volunteer.Name)
            .Select(assignment => assignment.ToResponse())
            .ToList();
        return new ShiftDetailResponse(
            ShiftMappings.ToResponse(shift),
            shift.Event.Title,
            AcceptsVolunteerChanges(shift),
            activeAssignments);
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
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var shift = await _changeableShiftFinder.GetChangeableAsync(shiftId);
        ShiftScheduleValidator.EnsureValid(request, shift.Event);

        await ApplyDetailsAsync(shift, request);
        shift.UpdatedAt = UtcNow();
        await _shiftRepository.SaveChangesAsync();

        var conflicts = await _conflictFinder.FindConflictsAsync(shift);
        return new ShiftUpdateResponse(ShiftMappings.ToResponse(shift), conflicts);
    }

    public async Task CancelShiftAsync(int shiftId)
    {
        var shift = await _changeableShiftFinder.GetChangeableAsync(shiftId);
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

    private bool AcceptsVolunteerChanges(Shift shift)
    {
        return _eventLifecycle.AcceptsChanges(shift.Event) && !shift.IsCancelled && !HasStarted(shift);
    }

    private void EnsureNotStarted(Shift shift)
    {
        if (HasStarted(shift))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.ShiftAlreadyStarted, shift.Title), ErrorCodes.ShiftAlreadyStarted);
        }
    }

    private bool HasStarted(Shift shift)
    {
        return shift.HasStartedBy(_timeProvider.GetLocalNow().DateTime);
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
