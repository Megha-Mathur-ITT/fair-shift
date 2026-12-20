namespace FairShift.WebAPI.Repository.Models.ResponseModels;

public record LoginResponse(
    string Token,
    DateTime ExpiresAt,
    int UserId,
    string Name,
    bool IsPlatformAdmin,
    IReadOnlyList<EventMembershipResponse> EventMemberships
);
