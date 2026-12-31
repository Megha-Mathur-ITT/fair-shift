using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class EventMemberRepository : IEventMemberRepository
{
    private readonly FairShiftDbContext _dbContext;

    public EventMemberRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> HasRoleAsync(int eventId, int userId, EventRole role)
    {
        return _dbContext.EventMembers.AnyAsync(member =>
            member.EventId == eventId && member.UserId == userId && member.Role == role);
    }

    public Task<bool> HasRoleOnAnyEventAsync(int userId, EventRole role)
    {
        return _dbContext.EventMembers.AnyAsync(member => member.UserId == userId && member.Role == role);
    }

    public Task<EventMember?> FindByEventAndUserAsync(int eventId, int userId)
    {
        return _dbContext.EventMembers.FirstOrDefaultAsync(member =>
            member.EventId == eventId && member.UserId == userId);
    }

    public Task<List<int>> GetUserIdsWithRoleAsync(int eventId, EventRole role)
    {
        return _dbContext.EventMembers
            .Where(member => member.EventId == eventId && member.Role == role)
            .Select(member => member.UserId)
            .ToListAsync();
    }

    public void Add(EventMember member)
    {
        _dbContext.EventMembers.Add(member);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
