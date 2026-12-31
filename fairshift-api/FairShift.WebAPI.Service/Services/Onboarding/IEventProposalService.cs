using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Onboarding;

public interface IEventProposalService
{
    Task<EventProposalResponse> SubmitProposalAsync(int userId, SubmitEventProposalRequest request);
    Task<IReadOnlyList<EventProposalResponse>> GetProposalsAsync(ReviewStatus status);
    Task<IReadOnlyList<EventProposalResponse>> GetMyProposalsAsync(int userId);
    Task<EventProposalResponse> ApproveProposalAsync(int proposalId, int reviewerUserId, ReviewDecisionRequest review);
    Task<EventProposalResponse> RejectProposalAsync(int proposalId, int reviewerUserId, ReviewDecisionRequest review);
}
