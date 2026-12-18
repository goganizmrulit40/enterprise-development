using AutoService.Contracts.Dtos;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис аутентификации пользователей.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Проверить учетные данные и создать JWT.
    /// </summary>
    /// <param name="loginDto">Данные для входа (логин и пароль).</param>
    /// <returns>JWT-токен и срок его действия либо null, если учетные данные неверны.</returns>
    public Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto);
}