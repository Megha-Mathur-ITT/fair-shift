using FairShift.WebAPI.Repository.Data;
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

    public Task<bool> HasRoleAsync(int eventId, int userId, EventRole role) =>
        _dbContext.EventMembers.AnyAsync(member =>
            member.EventId == eventId && member.UserId == userId && member.Role == role);
}
