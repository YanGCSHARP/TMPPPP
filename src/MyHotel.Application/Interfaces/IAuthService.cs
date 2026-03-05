using MyHotel.Application.DTOs;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// Сервис аутентификации и регистрации.
/// Реализация — в Infrastructure (зависит от хэширования, JWT, EF).
/// </summary>
public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterRequestDto request, CancellationToken ct = default);
    Task<AuthResultDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct = default);
}
