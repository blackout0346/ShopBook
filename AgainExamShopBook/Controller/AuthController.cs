using System.Security.Authentication;
using AgainExamShopBook.Dtos.Auth;
using AgainExamShopBook.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgainExamShopBook.Controller;

[Route("api/auth")]
[ApiController]

[EnableRateLimiting("sliding_window")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [ProducesResponseType( 200)]
    [ProducesResponseType( 400)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _authService.RegisterAsync(request);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (AuthenticationException ex)
        {
            return BadRequest(new {message = ex.Message});
        }
    }

    [HttpPost("login")]
    [ProducesResponseType( 200)]
    [ProducesResponseType( 400)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _authService.LoginAsync(request);
            return Ok(result);
        }
        catch (AuthenticationException)
        {
            return Unauthorized(new { message = "Invalid login or password." });
        }
    }

   
}