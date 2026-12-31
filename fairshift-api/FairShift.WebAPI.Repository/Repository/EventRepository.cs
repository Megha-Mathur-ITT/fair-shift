using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class EventRepository : IEventRepository
{
    private readonly FairShiftDbContext _dbContext;

    public EventRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Event?> FindByIdAsync(int eventId)
    {
        return _dbContext.Events.FirstOrDefaultAsync(@event => @event.Id == eventId);
    }

    public Task<List<Event>> GetAllAsync()
    {
        return EventsOrderedByStartDate().ToListAsync();
    }

    public Task<List<Event>> GetCoordinatedByUserAsync(int userId)
    {
        return EventsOrderedByStartDate()
            .Where(@event => @event.Members.Any(member =>
                member.UserId == userId && member.Role == EventRole.Coordinator))
            .ToListAsync();
    }

    public Task<List<Event>> GetNotClosedWithoutMemberAsync(int userId)
    {
        return EventsOrderedByStartDate()
            .Where(@event => @event.Status != EventStatus.Closed
                && !@event.Members.Any(member => member.UserId == userId))
            .ToListAsync();
    }

    public void Add(Event @event)
    {
        _dbContext.Events.Add(@event);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<Event> EventsOrderedByStartDate()
    {
        return _dbContext.Events
            .OrderBy(@event => @event.StartDate)
            .ThenBy(@event => @event.Title);
    }
}
