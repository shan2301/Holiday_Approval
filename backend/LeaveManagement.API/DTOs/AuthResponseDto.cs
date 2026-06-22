namespace LeaveManagement.API.DTOs;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public int ExpiresIn { get; set; }

    public string Email { get; set; } = string.Empty;
}