using LeaveManagement.API.DTOs;
using LeaveManagement.API.Exceptions;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthController(
        IAuthService authService,
        IRefreshTokenService refreshTokenService)
    {
        _authService = authService;
        _refreshTokenService = refreshTokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto dto)
    {
        try
        {
            var result =
                await _authService.LoginAsync(dto);

            return Ok(result);
        }
        catch (AccountLockedException ex)
        {
            return StatusCode(
                StatusCodes.Status423Locked,
                new { Message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(
                new { Message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        RefreshTokenRequestDto dto)
    {
        var result =
            await _refreshTokenService.RefreshAsync(
                dto.RefreshToken);

        if (result == null)
        {
            return Unauthorized(
                new { Message = "Invalid or expired refresh token" });
        }

        return Ok(result);
    }
}
