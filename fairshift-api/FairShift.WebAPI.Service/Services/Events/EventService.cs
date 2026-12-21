using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Events;

internal class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;

    public EventService(IEventRepository eventRepository, IUserRepository userRepository)
    {
        _eventRepository = eventRepository;
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<EventSummaryResponse>> GetEventsVisibleToUserAsync(int userId)
    {
        var events = await _userRepository.IsActivePlatformAdminAsync(userId)
            ? await _eventRepository.GetAllAsync()
            : await _eventRepository.GetCoordinatedByUserAsync(userId);

        return events.Select(ToSummaryResponse).ToList();
    }

    private static EventSummaryResponse ToSummaryResponse(Event @event)
    {
        return new EventSummaryResponse(@event.Id, @event.Title, @event.StartDate, @event.EndDate, @event.Status);
    }
}
