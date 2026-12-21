using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class EventJoinRequestRepository : IEventJoinRequestRepository
{
    private readonly FairShiftDbContext _dbContext;

    public EventJoinRequestRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EventJoinRequest?> FindByIdAsync(int requestId)
    {
        return RequestsWithEventAndRequester().FirstOrDefaultAsync(request => request.Id == requestId);
    }

    public Task<int?> FindEventIdAsync(int requestId)
    {
        return _dbContext.EventJoinRequests
            .Where(request => request.Id == requestId)
            .Select(request => (int?)request.EventId)
            .FirstOrDefaultAsync();
    }

    public Task<bool> HasPendingAsync(int eventId, int userId)
    {
        return _dbContext.EventJoinRequests.AnyAsync(request =>
            request.EventId == eventId && request.UserId == userId && request.Status == ReviewStatus.Pending);
    }

    public Task<List<EventJoinRequest>> GetByEventAndStatusAsync(int eventId, ReviewStatus status)
    {
        return RequestsWithEventAndRequester()
            .Where(request => request.EventId == eventId && request.Status == status)
            .OrderBy(request => request.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<EventJoinRequest>> GetByUserAsync(int userId)
    {
        return RequestsWithEventAndRequester()
            .Where(request => request.UserId == userId)
            .OrderByDescending(request => request.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public void Add(EventJoinRequest request)
    {
        _dbContext.EventJoinRequests.Add(request);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<EventJoinRequest> RequestsWithEventAndRequester()
    {
        return _dbContext.EventJoinRequests
            .Include(request => request.Event)
            .Include(request => request.User)
            .ThenInclude(user => user.UserSkills)
            .ThenInclude(userSkill => userSkill.Skill);
    }
}
