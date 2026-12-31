using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record CurrentUserResponse(
    int UserId,
    string Name,
    string Email,
    bool IsPlatformAdmin,
    AccountStatus AccountStatus,
    IReadOnlyList<EventMembershipResponse> EventMemberships
);
