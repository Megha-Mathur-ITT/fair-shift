using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class AssignmentRepository : IAssignmentRepository
{
    private readonly FairShiftDbContext _dbContext;

    public AssignmentRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Assignment>> GetActiveForShiftAsync(int shiftId)
    {
        return ActiveAssignments()
            .Include(assignment => assignment.Volunteer)
            .ThenInclude(volunteer => volunteer.UserSkills)
            .Where(assignment => assignment.ShiftId == shiftId)
            .ToListAsync();
    }

    public Task<List<Assignment>> GetActiveForVolunteersAsync(IReadOnlyCollection<int> volunteerIds)
    {
        return ActiveAssignments()
            .Include(assignment => assignment.Shift)
            .Where(assignment => volunteerIds.Contains(assignment.VolunteerId) && !assignment.Shift.IsCancelled)
            .ToListAsync();
    }

    public Task<List<Assignment>> GetActiveForVolunteerAsync(int volunteerId)
    {
        return ActiveAssignments()
            .Include(assignment => assignment.Shift)
            .ThenInclude(shift => shift.Event)
            .Include(assignment => assignment.Shift)
            .ThenInclude(shift => shift.RequiredSkill)
            .Where(assignment => assignment.VolunteerId == volunteerId && !assignment.Shift.IsCancelled)
            .OrderBy(assignment => assignment.Shift.StartTime)
            .ThenBy(assignment => assignment.Shift.Title)
            .AsSplitQuery()
            .ToListAsync();
    }

    public Task<List<Assignment>> GetOverduePendingAsync(DateTime utcNow)
    {
        return _dbContext.Assignments
            .Include(assignment => assignment.Shift)
            .ThenInclude(shift => shift.Event)
            .Include(assignment => assignment.Volunteer)
            .Where(assignment => assignment.Status == AssignmentStatus.Pending
                && assignment.ResponseDeadline != null
                && assignment.ResponseDeadline < utcNow)
            .ToListAsync();
    }

    public Task<Assignment?> FindByIdAsync(int assignmentId)
    {
        return _dbContext.Assignments
            .Include(assignment => assignment.Shift)
            .ThenInclude(shift => shift.Event)
            .Include(assignment => assignment.Volunteer)
            .FirstOrDefaultAsync(assignment => assignment.Id == assignmentId);
    }

    public Task<int?> FindEventIdAsync(int assignmentId)
    {
        return _dbContext.Assignments
            .Where(assignment => assignment.Id == assignmentId)
            .Select(assignment => (int?)assignment.Shift.EventId)
            .FirstOrDefaultAsync();
    }

    public void Add(Assignment assignment)
    {
        _dbContext.Assignments.Add(assignment);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<Assignment> ActiveAssignments()
    {
        return _dbContext.Assignments.Where(assignment =>
            assignment.Status == AssignmentStatus.Pending || assignment.Status == AssignmentStatus.Confirmed);
    }
}
