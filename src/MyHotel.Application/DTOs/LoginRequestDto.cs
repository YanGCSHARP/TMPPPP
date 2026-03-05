namespace MyHotel.Application.DTOs;

/// <summary>Запрос на логин.</summary>
public class LoginRequestDto
{
    public string EmailOrUsername { get; set; } = null!;
    public string Password { get; set; } = null!;
}
