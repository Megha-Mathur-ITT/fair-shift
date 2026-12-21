using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryReactivationRequestRepository : IReactivationRequestRepository
{
    private readonly InMemoryUserRepository _userRepository;
    private readonly List<ReactivationRequest> _pendingRequests = [];

    public InMemoryReactivationRequestRepository(InMemoryUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<ReactivationRequest> SavedRequests { get; } = [];

    public Task<ReactivationRequest?> FindWithUserByIdAsync(int requestId) =>
        Task.FromResult(SavedRequests.FirstOrDefault(request => request.Id == requestId));

    public Task<bool> HasPendingRequestForUserAsync(int userId) =>
        Task.FromResult(SavedRequests.Any(request =>
            request.UserId == userId && request.Status == ReactivationRequestStatus.Pending));

    public Task<List<ReactivationRequest>> GetByStatusWithUsersAsync(ReactivationRequestStatus status) =>
        Task.FromResult(SavedRequests.Where(request => request.Status == status).ToList());

    public void Add(ReactivationRequest request) => _pendingRequests.Add(request);

    public Task SaveChangesAsync()
    {
        foreach (var request in _pendingRequests)
        {
            request.Id = SavedRequests.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            request.User = _userRepository.SavedUsers.Single(user => user.Id == request.UserId);
            SavedRequests.Add(request);
        }

        _pendingRequests.Clear();
        return Task.CompletedTask;
    }
}
