using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Events;

public interface IEventMembershipService
{
    Task<EventMembershipResponse> GrantMembershipAsync(int eventId, int userId, EventRole role);
    Task RevokeMembershipAsync(int eventId, int userId);
}
