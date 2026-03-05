namespace MyHotel.Application.DTOs;

/// <summary>Запрос на смену пароля.</summary>
public class ChangePasswordRequestDto
{
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}
