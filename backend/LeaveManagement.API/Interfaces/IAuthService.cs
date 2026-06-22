using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}