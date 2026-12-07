using Microsoft.AspNetCore.Mvc;
using movie_AI_BE.Models.Responces;
using movie_AI_BE.AuthenticationRequests;
using movie_AI_BE.AuthenticationInputs;
using movie_AI_BE.Service.Interface;
using movie_AI_BE.Models.DTOs.Responses;

namespace movie_AI_BE.Controller;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("login")]
    public async Task Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var input = new LoginInput(
            Email: request.Email.Trim().ToLowerInvariant(),
            Password: request.Password,
            IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            DeviceId: Request.Cookies["device_id"],
            DeviceName: Request.Headers.UserAgent.ToString()
        );

        var user = await _authService.LoginAsync(input, ct);
        Console.WriteLine(user);
        return;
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
}