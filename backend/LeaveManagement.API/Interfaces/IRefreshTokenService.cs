using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IRefreshTokenService
{
    Task<string> CreateAsync(int userId);

    Task<AuthResponseDto?> RefreshAsync(
        string refreshToken);
}
