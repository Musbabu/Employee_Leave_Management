using LeaveMgmt.Application.DTOs;
using LeaveMgmt.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        try
        {
            var result = await _auth.LoginAsync(dto.Email, dto.Password);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }
}
