using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Onboarding;

internal static class OnboardingMappings
{
    public static EventProposalResponse ToResponse(this EventProposal proposal)
    {
        return new EventProposalResponse(
            proposal.Id,
            proposal.User.ToRequesterResponse(),
            proposal.Title,
            proposal.Venue,
            proposal.StartDate,
            proposal.EndDate,
            proposal.MatchingStrategy,
            proposal.Message,
            proposal.Status,
            proposal.CreatedAt.AsUtc(),
            proposal.ReviewedAt.AsUtc(),
            proposal.ReviewNote,
            proposal.CreatedEventId);
    }

    public static EventJoinRequestResponse ToResponse(this EventJoinRequest joinRequest)
    {
        return new EventJoinRequestResponse(
            joinRequest.Id,
            joinRequest.EventId,
            joinRequest.Event.Title,
            joinRequest.User.ToRequesterResponse(),
            joinRequest.Message,
            joinRequest.Status,
            joinRequest.CreatedAt.AsUtc(),
            joinRequest.ReviewedAt.AsUtc(),
            joinRequest.ReviewNote);
    }

    private static RequesterResponse ToRequesterResponse(this User user)
    {
        var skillNames = user.UserSkills.Select(userSkill => userSkill.Skill.Name).Order().ToList();
        return new RequesterResponse(user.Id, user.Name, user.Email, skillNames);
    }
}
