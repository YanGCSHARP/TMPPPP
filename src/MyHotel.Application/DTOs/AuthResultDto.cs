using MyHotel.Domain.Enums;

namespace MyHotel.Application.DTOs;

/// <summary>Результат успешной аутентификации.</summary>
public class AuthResultDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public UserRole Role { get; set; }
    public Guid? CustomerId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
