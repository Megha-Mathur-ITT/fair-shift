using System.Security.Claims;
using FairShift.WebAPI.Service.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace FairShift.WebAPI.Test.Auth;

internal static class AuthorizationContexts
{
    public static AuthorizationHandlerContext For(
        IAuthorizationRequirement requirement,
        int userId,
        (string Key, int Id)? routeValue = null)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(FairShiftClaimTypes.UserId, userId.ToString())], "Test"));
        var httpContext = new DefaultHttpContext();
        if (routeValue is { } route)
        {
            httpContext.Request.RouteValues[route.Key] = route.Id.ToString();
        }

        return new AuthorizationHandlerContext([requirement], user, httpContext);
    }
}
