using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Test.Fakes;

internal class InMemoryEventJoinRequestRepository : IEventJoinRequestRepository
{
    private readonly InMemoryEventRepository _eventRepository;
    private readonly InMemoryUserRepository _userRepository;
    private readonly List<EventJoinRequest> _pendingRequests = [];

    public InMemoryEventJoinRequestRepository(
        InMemoryEventRepository eventRepository,
        InMemoryUserRepository userRepository)
    {
        _eventRepository = eventRepository;
        _userRepository = userRepository;
    }

    public List<EventJoinRequest> SavedRequests { get; } = [];

    public Task<EventJoinRequest?> FindByIdAsync(int requestId) =>
        Task.FromResult(SavedRequests.FirstOrDefault(request => request.Id == requestId));

    public Task<int?> FindEventIdAsync(int requestId) =>
        Task.FromResult(SavedRequests.FirstOrDefault(request => request.Id == requestId)?.EventId);

    public Task<bool> HasPendingAsync(int eventId, int userId) =>
        Task.FromResult(SavedRequests.Any(request =>
            request.EventId == eventId && request.UserId == userId && request.Status == ReviewStatus.Pending));

    public Task<List<EventJoinRequest>> GetByEventAndStatusAsync(int eventId, ReviewStatus status) =>
        Task.FromResult(SavedRequests.Where(request => request.EventId == eventId && request.Status == status).ToList());

    public Task<List<EventJoinRequest>> GetByUserAsync(int userId) =>
        Task.FromResult(SavedRequests.Where(request => request.UserId == userId).ToList());

    public void Add(EventJoinRequest request) => _pendingRequests.Add(request);

    public Task SaveChangesAsync()
    {
        foreach (var request in _pendingRequests)
        {
            request.Id = SavedRequests.Select(saved => saved.Id).DefaultIfEmpty().Max() + 1;
            request.Event = _eventRepository.SavedEvents.Single(evt => evt.Id == request.EventId);
            request.User = _userRepository.SavedUsers.Single(user => user.Id == request.UserId);
            SavedRequests.Add(request);
        }

        _pendingRequests.Clear();
        return Task.CompletedTask;
    }
}
