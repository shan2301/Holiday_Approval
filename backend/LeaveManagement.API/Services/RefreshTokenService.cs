using System.Security.Cryptography;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;
using Microsoft.Extensions.Configuration;

namespace LeaveManagement.API.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IGenericRepository<RefreshToken>
        _refreshTokenRepository;

    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;

    public RefreshTokenService(
        IGenericRepository<RefreshToken> refreshTokenRepository,
        IGenericRepository<User> userRepository,
        IGenericRepository<Role> roleRepository,
        IJwtService jwtService,
        IConfiguration configuration)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<string> CreateAsync(int userId)
    {
        var token = GenerateTokenValue();
        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(
                GetRefreshTokenDays()),
            CreatedAt = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveAsync();

        return token;
    }

    public async Task<AuthResponseDto?> RefreshAsync(
        string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var storedToken =
            await _refreshTokenRepository.FindAsync(
                x => x.Token == refreshToken);

        if (storedToken == null
            || !storedToken.IsActive)
        {
            return null;
        }

        var user =
            await _userRepository.GetByIdAsync(
                storedToken.UserId);

        if (user == null || !user.IsActive)
            return null;

        if (user.LockoutEnd.HasValue
            && user.LockoutEnd > DateTime.UtcNow)
        {
            return null;
        }

        var role =
            await _roleRepository.GetByIdAsync(
                user.RoleId);

        if (role == null)
            return null;

        storedToken.RevokedAt = DateTime.UtcNow;
        _refreshTokenRepository.Update(storedToken);

        var newRefreshToken =
            await CreateAsync(user.Id);

        return new AuthResponseDto
        {
            Email = user.Email,
            Token = _jwtService.GenerateToken(
                user.Id,
                user.Email,
                role.Name),
            RefreshToken = newRefreshToken,
            ExpiresIn = _jwtService.GetAccessTokenMinutes()
                * 60
        };
    }

    private static string GenerateTokenValue()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(bytes);
    }

    private int GetRefreshTokenDays()
    {
        return _configuration.GetValue(
            "Jwt:RefreshTokenDays",
            7);
    }
}
