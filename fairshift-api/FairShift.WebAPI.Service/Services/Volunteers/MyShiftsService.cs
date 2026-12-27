using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Volunteers;

internal class MyShiftsService : IMyShiftsService
{
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;
    private readonly IShiftReminderService _shiftReminderService;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly TimeProvider _timeProvider;

    public MyShiftsService(
        IPendingAssignmentExpiry pendingAssignmentExpiry,
        IShiftReminderService shiftReminderService,
        IAssignmentRepository assignmentRepository,
        TimeProvider timeProvider)
    {
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
        _shiftReminderService = shiftReminderService;
        _assignmentRepository = assignmentRepository;
        _timeProvider = timeProvider;
    }

    public async Task<MyShiftsResponse> GetMyShiftsAsync(int volunteerId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        await _shiftReminderService.RaiseDueRemindersAsync(volunteerId);
        var assignments = await _assignmentRepository.GetActiveForVolunteerAsync(volunteerId);
        return new MyShiftsResponse(HoursThisWeek(assignments), UpcomingShifts(assignments));
    }

    private double HoursThisWeek(IReadOnlyList<Assignment> assignments)
    {
        var week = CurrentWeek();
        return assignments
            .Where(assignment => assignment.Status == AssignmentStatus.Confirmed && week.Contains(assignment.Shift.StartDay()))
            .Sum(assignment => assignment.Shift.Duration().TotalHours);
    }

    private IReadOnlyList<MyShiftResponse> UpcomingShifts(IReadOnlyList<Assignment> assignments)
    {
        var now = _timeProvider.GetLocalNow().DateTime;
        return assignments
            .Where(assignment => assignment.Shift.EndTime > now)
            .Select(ToResponse)
            .ToList();
    }

    private WeekRange CurrentWeek()
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        var daysFromMonday = ((int)today.DayOfWeek + 6) % 7;
        var monday = today.AddDays(-daysFromMonday);
        return new WeekRange(monday, monday.AddDays(7));
    }

    private static MyShiftResponse ToResponse(Assignment assignment)
    {
        var shift = assignment.Shift;
        return new MyShiftResponse(
            assignment.Id,
            shift.Id,
            shift.EventId,
            shift.Event.Title,
            shift.Title,
            shift.StartTime,
            shift.EndTime,
            shift.RequiredSkill?.Name,
            assignment.Status,
            assignment.ResponseDeadline.AsUtc(),
            shift.Duration().TotalHours);
    }

    private readonly record struct WeekRange(DateOnly Start, DateOnly End)
    {
        public bool Contains(DateOnly day) => day >= Start && day < End;
    }
}
