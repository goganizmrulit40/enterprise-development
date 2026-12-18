using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoService.Api.Options;
using AutoService.Contracts.Dtos;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AutoService.Api.Services;

/// <summary>
/// Сервис проверки учетных данных и создания JWT.
/// </summary>
/// <param name="userRepository">Репозиторий пользователей для поиска по логину.</param>
/// <param name="jwtOptions">Настройки JWT (ключ, издатель, аудитория).</param>
public class AuthService(IUserRepository userRepository, IOptions<JwtOptions> jwtOptions) : IAuthService
{
    private static readonly PasswordHasher<User> _passwordHasher = new();

    private readonly JwtOptions _jwt = jwtOptions.Value;

    /// <summary>
    /// Проверить учетные данные пользователя и создать JWT.
    /// </summary>
    /// <param name="loginDto">Данные для входа (логин и пароль).</param>
    /// <returns>JWT-токен и срок его действия либо null, если учетные данные неверны.</returns>
    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto)
    {
        var user = await userRepository.GetByUsernameAsync(loginDto.Username);
        if (user is null) return null;

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
        if (verificationResult == PasswordVerificationResult.Failed) return null;

        var expiresAt = DateTime.UtcNow.AddHours(1);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}