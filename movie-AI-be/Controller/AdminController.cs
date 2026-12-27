using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using movie_AI_BE.Authorization;

namespace movie_AI_BE.Controller;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    public AdminController()
    {
    }

    [HttpGet("content")]
    public async Task<IActionResult> GetContents(CancellationToken ct)
    {
        return Ok();
    }

    [HttpPost("content")]
    public async Task<IActionResult> PostContents([FromBody] CancellationToken ct)
    {
        return Ok();
    }
}
