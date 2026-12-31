using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Events;

public interface IEventService
{
    Task<IReadOnlyList<EventResponse>> GetEventsVisibleToUserAsync(int userId);
    Task<IReadOnlyList<EventResponse>> GetJoinableEventsAsync(int userId);
    Task<EventResponse> GetEventAsync(int eventId);
    Task<EventResponse> CreateEventAsync(int creatorUserId, CreateEventRequest request);
    Task<EventResponse> UpdateEventAsync(int eventId, UpdateEventRequest request);
    Task<EventResponse> ChangeMatchingStrategyAsync(int eventId, MatchingStrategyType matchingStrategy);
    Task<EventResponse> CloseEventAsync(int eventId);
}
