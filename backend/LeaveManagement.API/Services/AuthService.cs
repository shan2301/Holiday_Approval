using LeaveManagement.API.Configuration;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Exceptions;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;
using Microsoft.Extensions.Options;

namespace LeaveManagement.API.Services;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly SecuritySettings _securitySettings;

    public AuthService(
        IGenericRepository<User> userRepository,
        IGenericRepository<Role> roleRepository,
        IJwtService jwtService,
        IRefreshTokenService refreshTokenService,
        IOptions<SecuritySettings> securitySettings)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _jwtService = jwtService;
        _refreshTokenService = refreshTokenService;
        _securitySettings = securitySettings.Value;
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginDto dto)
    {
        var user = await _userRepository.FindAsync(
            x => x.Email == dto.Email);

        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid email or password");

        if (IsAccountLocked(user))
        {
            throw new AccountLockedException(
                user.LockoutEnd!.Value);
        }

        var isPasswordValid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!isPasswordValid)
        {
            await RegisterFailedLoginAsync(user);

            throw new UnauthorizedAccessException(
                "Invalid email or password");
        }

        await ResetFailedLoginAsync(user);

        var role = await _roleRepository.GetByIdAsync(
            user.RoleId)
            ?? throw new UnauthorizedAccessException(
                "Invalid email or password");

        var refreshToken =
            await _refreshTokenService.CreateAsync(
                user.Id);

        return new AuthResponseDto
        {
            Email = user.Email,
            Token = _jwtService.GenerateToken(
                user.Id,
                user.Email,
                role.Name),
            RefreshToken = refreshToken,
            ExpiresIn = _jwtService.GetAccessTokenMinutes()
                * 60
        };
    }

    private static bool IsAccountLocked(User user)
    {
        return user.LockoutEnd.HasValue
            && user.LockoutEnd > DateTime.UtcNow;
    }

    private async Task RegisterFailedLoginAsync(
        User user)
    {
        user.FailedLoginAttempts++;

        if (user.FailedLoginAttempts
            >= _securitySettings.MaxFailedLoginAttempts)
        {
            user.LockoutEnd = DateTime.UtcNow.AddMinutes(
                _securitySettings.LockoutMinutes);
            user.FailedLoginAttempts = 0;
        }

        _userRepository.Update(user);
        await _userRepository.SaveAsync();

        if (IsAccountLocked(user))
        {
            throw new AccountLockedException(
                user.LockoutEnd!.Value);
        }
    }

    private async Task ResetFailedLoginAsync(User user)
    {
        if (user.FailedLoginAttempts == 0
            && user.LockoutEnd == null)
        {
            return;
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;

        _userRepository.Update(user);
        await _userRepository.SaveAsync();
    }
}
