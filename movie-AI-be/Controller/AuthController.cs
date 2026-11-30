using Microsoft.AspNetCore.Mvc;
using movie_AI_BE.Models.Responces;
using movie_AI_BE.AuthenticationResponses;
using movie_AI_BE.AuthenticationInputs;

namespace movie_AI_BE.Controller;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    public async Task Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var input = new LoginInput(request.Email, request.Password);

        Console.WriteLine(input.Email);
        Console.WriteLine(input.Password);
        return;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponses<object>>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var input = new RegisterInput(request.Name, request.Email, request.Password);
        
        return;
    }
}