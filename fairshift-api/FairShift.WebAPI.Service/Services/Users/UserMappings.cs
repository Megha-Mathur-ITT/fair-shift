using FairShift.WebAPI.Common.Utils;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Users;

internal static class UserMappings
{
    public static List<EventMembershipResponse> ToMembershipResponses(this User user)
    {
        return user.EventMemberships
            .OrderBy(membership => membership.Event.Title)
            .Select(membership => new EventMembershipResponse(
                membership.EventId,
                membership.Event.Title,
                membership.Role))
            .ToList();
    }

    public static CurrentUserResponse ToCurrentUserResponse(this User user)
    {
        return new CurrentUserResponse(
            user.Id,
            user.Name,
            user.Email,
            user.IsPlatformAdmin,
            user.AccountStatus,
            user.ToMembershipResponses());
    }

    public static UserSummaryResponse ToSummaryResponse(this User user)
    {
        return new UserSummaryResponse(
            user.Id,
            user.Name,
            user.Email,
            user.IsPlatformAdmin,
            user.AccountStatus,
            user.LastLoginAt.AsUtc(),
            user.CreatedAt.AsUtc(),
            user.ToMembershipResponses());
    }
}
