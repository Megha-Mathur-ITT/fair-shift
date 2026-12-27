using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class ShiftRepository : IShiftRepository
{
    private readonly FairShiftDbContext _dbContext;

    public ShiftRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Shift>> GetByEventAsync(int eventId)
    {
        return ShiftsWithSkillAndAssignments()
            .Include(shift => shift.Event)
            .Where(shift => shift.EventId == eventId)
            .OrderBy(shift => shift.StartTime)
            .ThenBy(shift => shift.Title)
            .ToListAsync();
    }

    public Task<Shift?> FindByIdAsync(int shiftId)
    {
        return ShiftsWithSkillAndAssignments()
            .Include(shift => shift.Event)
            .Include(shift => shift.Assignments)
            .ThenInclude(assignment => assignment.Volunteer)
            .FirstOrDefaultAsync(shift => shift.Id == shiftId);
    }

    public Task<List<Shift>> GetUpcomingInVolunteeredEventsAsync(int userId, DateTime startsAfter)
    {
        return ShiftsWithSkillAndAssignments()
            .Include(shift => shift.Event)
            .Where(shift => !shift.IsCancelled
                && shift.StartTime > startsAfter
                && shift.Event.Status != EventStatus.Closed
                && shift.Event.Members.Any(member => member.UserId == userId && member.Role == EventRole.Volunteer))
            .OrderBy(shift => shift.StartTime)
            .ThenBy(shift => shift.Title)
            .ToListAsync();
    }

    public Task<int?> FindEventIdAsync(int shiftId)
    {
        return _dbContext.Shifts
            .Where(shift => shift.Id == shiftId)
            .Select(shift => (int?)shift.EventId)
            .FirstOrDefaultAsync();
    }

    public void Add(Shift shift)
    {
        _dbContext.Shifts.Add(shift);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<Shift> ShiftsWithSkillAndAssignments()
    {
        return _dbContext.Shifts
            .Include(shift => shift.RequiredSkill)
            .Include(shift => shift.Assignments);
    }
}
