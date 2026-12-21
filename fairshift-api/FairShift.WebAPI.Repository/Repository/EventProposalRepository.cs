using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class EventProposalRepository : IEventProposalRepository
{
    private readonly FairShiftDbContext _dbContext;

    public EventProposalRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EventProposal?> FindByIdAsync(int proposalId)
    {
        return ProposalsWithRequester().FirstOrDefaultAsync(proposal => proposal.Id == proposalId);
    }

    public Task<bool> HasPendingForUserAsync(int userId)
    {
        return _dbContext.EventProposals.AnyAsync(proposal =>
            proposal.UserId == userId && proposal.Status == ReviewStatus.Pending);
    }

    public Task<List<EventProposal>> GetByStatusAsync(ReviewStatus status)
    {
        return ProposalsWithRequester()
            .Where(proposal => proposal.Status == status)
            .OrderBy(proposal => proposal.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<EventProposal>> GetByUserAsync(int userId)
    {
        return ProposalsWithRequester()
            .Where(proposal => proposal.UserId == userId)
            .OrderByDescending(proposal => proposal.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public void Add(EventProposal proposal)
    {
        _dbContext.EventProposals.Add(proposal);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<EventProposal> ProposalsWithRequester()
    {
        return _dbContext.EventProposals
            .Include(proposal => proposal.User)
            .ThenInclude(user => user.UserSkills)
            .ThenInclude(userSkill => userSkill.Skill);
    }
}
