namespace MyHotel.Application.DTOs;

/// <summary>
/// Запрос на изменение дат бронирования (endpoint POST /api/bookings/{id}/modify-dates).
/// </summary>
public class ModifyDatesRequestDto
{
    public DateTime NewCheckIn { get; set; }
    public DateTime NewCheckOut { get; set; }
}
