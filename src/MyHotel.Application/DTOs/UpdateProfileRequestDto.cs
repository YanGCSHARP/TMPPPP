namespace MyHotel.Application.DTOs;

/// <summary>Запрос на обновление профиля.</summary>
public class UpdateProfileRequestDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Phone { get; set; }
}
