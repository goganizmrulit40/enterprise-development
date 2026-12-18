using AutoService.Contracts.Dtos;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Контроллер аутентификации пользователей.
/// </summary>
/// <param name="authService">Сервис аутентификации.</param>
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Войти по имени пользователя и паролю.
    /// </summary>
    /// <param name="loginDto">Учетные данные пользователя (логин и пароль).</param>
    /// <returns>JWT-токен и срок его действия или 401 Unauthorized при неверных данных.</returns>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto loginDto)
    {
        var response = await authService.LoginAsync(loginDto);
        if (response is null) return Unauthorized();

        return Ok(response);
    }
}