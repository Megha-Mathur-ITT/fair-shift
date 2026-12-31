using FairShift.WebAPI.Extensions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Service.Services.Auth;
using FairShift.WebAPI.Service.Services.Reactivation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IReactivationService _reactivationService;

    public AuthController(IAuthService authService, IReactivationService reactivationService)
    {
        _authService = authService;
        _reactivationService = reactivationService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<LoginResponse> Login(LoginRequest request)
    {
        return _authService.LoginAsync(request);
    }

    [HttpGet("me")]
    [Authorize]
    public Task<CurrentUserResponse> GetCurrentUser()
    {
        return _authService.GetCurrentUserAsync(User.GetUserId());
    }

    [HttpPost("reactivation-requests")]
    [AllowAnonymous]
    public async Task<ActionResult<ReactivationSubmittedResponse>> SubmitReactivationRequest(
        SubmitReactivationRequest request)
    {
        var response = await _reactivationService.SubmitReactivationRequestAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
