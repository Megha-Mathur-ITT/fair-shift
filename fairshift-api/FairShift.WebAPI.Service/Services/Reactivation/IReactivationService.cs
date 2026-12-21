using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Reactivation;

public interface IReactivationService
{
    Task<ReactivationSubmittedResponse> SubmitReactivationRequestAsync(SubmitReactivationRequest request);
    Task<IReadOnlyList<ReactivationRequestResponse>> GetReactivationRequestsAsync(ReactivationRequestStatus status);
    Task<ReactivationRequestResponse> ApproveReactivationRequestAsync(
        int requestId,
        int adminUserId,
        ReviewReactivationRequest review);

    Task<ReactivationRequestResponse> RejectReactivationRequestAsync(
        int requestId,
        int adminUserId,
        ReviewReactivationRequest review);
}
