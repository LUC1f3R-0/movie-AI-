using Microsoft.AspNetCore.Mvc;
using movie_AI_BE.Models.Responces;
using movie_AI_BE.AuthenticationRequests;
using movie_AI_BE.AuthenticationInputs;
using movie_AI_BE.Service.Interface;
using movie_AI_BE.Models.DTOs.Responses;
using movie_AI_BE.Security.Interface;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using movie_AI_BE.Services.Interface;

namespace movie_AI_BE.Controller;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICookieService _cookieService;
    private readonly ITokenRefreshService _tokenRefreshService;

    public AuthController(IAuthService authService, ICookieService cookieService, ITokenRefreshService tokenRefreshService)
    {
        _authService = authService;
        _cookieService = cookieService;
        _tokenRefreshService = tokenRefreshService;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userUuid = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userUuid))
            return Unauthorized();

        var user = await _authService.GetCurrentUserAsync(userUuid, ct);    
        
        return Ok(user);
    }
    
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponses<UserDto>>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var input = new LoginInput(
            Email: request.Email.Trim().ToLowerInvariant(),
            Password: request.Password,
            IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            DeviceId: Request.Cookies["device_id"],
            DeviceName: Request.Headers.UserAgent.ToString()
        );

        var user = await _authService.LoginAsync(input, ct);

        _cookieService.SetAuthCookie
        (
            Response,
            user.AccessToken,
            user.AccessTokenExpiresAt,
            user.RefreshToken,
            user.RefreshTokenExpiresAt
        );
        
        return StatusCode(StatusCodes.Status200OK, new ApiResponses<UserDto>
        {
            Success = true,
            Message = "login Success",
            Data = new UserDto
            (
                user.UserUuid,
                user.Name,
                user.Email,
                user.Role,
                user.Status,
                user.IsVerified
            )
        });
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponses<UserDto>>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var input = new RegisterInput(request.Name?.Trim(), request.Email.Trim().ToLowerInvariant(), request.Password, request.ConfirmPassword);
        var user = await _authService.RegisterAsync(input, ct);
        return StatusCode(StatusCodes.Status201Created, new ApiResponses<UserDto>
        {
            Success = true,
            Message = "Registreation success.",
            Data = user
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var refreshToken = Request.Cookies["refresh_token"];
        var refreshed = await _tokenRefreshService.RefreshToken(refreshToken!, ct);

        _cookieService.SetAuthCookie
        (
            Response,
            refreshed.AccessToken,
            refreshed.AccessTokenExpiresAt,
            refreshed.RefreshToken,
            refreshed.RefreshTokenExpiresAt
        );

        Console.WriteLine("runs this");
        return StatusCode(StatusCodes.Status200OK, new ApiResponses<UserDto>
        {
            Success = true,
            Message = "login Success",
            Data = new UserDto
            (
                refreshed.UserUuid,
                refreshed.Name,
                refreshed.Email,
                refreshed.Role,
                refreshed.Status,
                refreshed.IsVerified
            )
        });
    }
}