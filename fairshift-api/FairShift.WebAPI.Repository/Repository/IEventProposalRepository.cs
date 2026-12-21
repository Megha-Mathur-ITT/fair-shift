using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Repository;

public interface IEventProposalRepository
{
    Task<EventProposal?> FindByIdAsync(int proposalId);
    Task<bool> HasPendingForUserAsync(int userId);
    Task<List<EventProposal>> GetByStatusAsync(ReviewStatus status);
    Task<List<EventProposal>> GetByUserAsync(int userId);
    void Add(EventProposal proposal);
    Task SaveChangesAsync();
}
