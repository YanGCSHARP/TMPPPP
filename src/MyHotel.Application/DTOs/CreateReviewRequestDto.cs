namespace MyHotel.Application.DTOs;

/// <summary>Запрос на создание отзыва.</summary>
public class CreateReviewRequestDto
{
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
