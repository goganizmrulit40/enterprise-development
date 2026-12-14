namespace AutoService.Api.Options;

/// <summary>
/// Настройки JWT-аутентификации (секция конфигурации "Jwt").
/// </summary>
public class JwtOptions
{
    /// <summary>
    /// Имя секции конфигурации.
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Секретный ключ подписи токенов.
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// Издатель токенов (issuer).
    /// </summary>
    public required string Issuer { get; set; }

    /// <summary>
    /// Получатель токенов (audience).
    /// </summary>
    public required string Audience { get; set; }
}
