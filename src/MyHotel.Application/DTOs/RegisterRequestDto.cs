namespace MyHotel.Application.DTOs;

/// <summary>Запрос на регистрацию пользователя.</summary>
public class RegisterRequestDto
{
    public string Email { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
}
