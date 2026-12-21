using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Onboarding;

public interface IEventJoinRequestService
{
    Task<EventJoinRequestResponse> SubmitJoinRequestAsync(int eventId, int userId, SubmitEventJoinRequest request);
    Task<IReadOnlyList<EventJoinRequestResponse>> GetJoinRequestsAsync(int eventId, ReviewStatus status);
    Task<IReadOnlyList<EventJoinRequestResponse>> GetMyJoinRequestsAsync(int userId);
    Task<EventJoinRequestResponse> ApproveJoinRequestAsync(int requestId, int reviewerUserId, ReviewDecisionRequest review);
    Task<EventJoinRequestResponse> RejectJoinRequestAsync(int requestId, int reviewerUserId, ReviewDecisionRequest review);
}
