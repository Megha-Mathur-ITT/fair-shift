using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record UserSummaryResponse(
    int UserId,
    string Name,
    string Email,
    bool IsPlatformAdmin,
    AccountStatus AccountStatus,
    DateTime? LastLoginAt,
    DateTime CreatedAt,
    IReadOnlyList<EventMembershipResponse> EventMemberships
);
