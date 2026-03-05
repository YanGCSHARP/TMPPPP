namespace MyHotel.Application.DTOs;

/// <summary>
/// Запрос на повторение бронирования (ПАТТЕРН: PROTOTYPE).
/// </summary>
public class RepeatBookingRequestDto
{
    public DateTime NewCheckIn { get; set; }
    public DateTime NewCheckOut { get; set; }
}
