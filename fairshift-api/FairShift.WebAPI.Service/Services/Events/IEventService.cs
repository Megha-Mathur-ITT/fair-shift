using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Events;

public interface IEventService
{
    Task<IReadOnlyList<EventSummaryResponse>> GetEventsVisibleToUserAsync(int userId);
}
