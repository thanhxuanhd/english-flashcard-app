using EnglishFlashcard.Api.Services;
using Microsoft.AspNetCore.Mvc;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        AuthResponse? result = await auth.RegisterAsync(request, cancellationToken);
        if (result is null)
        {
            return Conflict("Registration failed.");
        }
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        AuthResponse? result = await auth.LoginAsync(request, cancellationToken);
        if (result is null)
        {
            return Unauthorized();
        }
        return Ok(result);
    }
}
