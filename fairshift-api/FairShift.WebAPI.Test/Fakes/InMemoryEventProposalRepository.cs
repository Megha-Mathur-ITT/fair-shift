using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventProposalRepository : IEventProposalRepository
{
    private readonly InMemoryUserRepository _userRepository;
    private readonly List<EventProposal> _pendingProposals = [];

    public InMemoryEventProposalRepository(InMemoryUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<EventProposal> SavedProposals { get; } = [];

    public Task<EventProposal?> FindByIdAsync(int proposalId) =>
        Task.FromResult(SavedProposals.FirstOrDefault(proposal => proposal.Id == proposalId));

    public Task<bool> HasPendingForUserAsync(int userId) =>
        Task.FromResult(SavedProposals.Any(proposal =>
            proposal.UserId == userId && proposal.Status == ReviewStatus.Pending));

    public Task<List<EventProposal>> GetByStatusAsync(ReviewStatus status) =>
        Task.FromResult(SavedProposals.Where(proposal => proposal.Status == status).ToList());

    public Task<List<EventProposal>> GetByUserAsync(int userId) =>
        Task.FromResult(SavedProposals.Where(proposal => proposal.UserId == userId).ToList());

    public void Add(EventProposal proposal) => _pendingProposals.Add(proposal);

    public Task SaveChangesAsync()
    {
        foreach (var proposal in _pendingProposals)
        {
            proposal.Id = SavedProposals.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            proposal.User = _userRepository.SavedUsers.Single(user => user.Id == proposal.UserId);
            SavedProposals.Add(proposal);
        }

        _pendingProposals.Clear();
        return Task.CompletedTask;
    }
}
