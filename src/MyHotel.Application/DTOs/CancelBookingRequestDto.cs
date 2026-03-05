namespace MyHotel.Application.DTOs;

/// <summary>
/// Запрос на отмену бронирования (endpoint POST /api/bookings/{id}/cancel).
/// </summary>
public class CancelBookingRequestDto
{
    public string Reason { get; set; } = "Cancelled by user";
}
