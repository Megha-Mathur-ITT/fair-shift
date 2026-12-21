using System.Security.Claims;
using FairShift.WebAPI.Service.Services.Security;

namespace FairShift.WebAPI.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool TryGetUserId(this ClaimsPrincipal principal, out int userId)
    {
        return int.TryParse(principal.FindFirstValue(FairShiftClaimTypes.UserId), out userId);
    }

    public static int GetUserId(this ClaimsPrincipal principal)
    {
        return principal.TryGetUserId(out var userId)
            ? userId
            : throw new InvalidOperationException("Authenticated principal has no user id claim.");
    }
}
