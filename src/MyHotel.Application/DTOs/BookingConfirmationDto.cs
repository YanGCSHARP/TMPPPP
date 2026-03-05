using MyHotel.Domain.Enums;

namespace MyHotel.Application.DTOs;

/// <summary>
/// Результат успешного создания бронирования.
/// Возвращается из BookingFacade в контроллер.
/// </summary>
public class BookingConfirmationDto
{
    public Guid BookingId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid RoomId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int Nights { get; set; }
    public int NumberOfGuests { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public BookingStatus Status { get; set; }
    public BookingType Type { get; set; }
    public decimal DiscountPercent { get; set; }
    public List<string> Extras { get; set; } = new();
    public string? PaymentTransactionId { get; set; }
    public DateTime CreatedAt { get; set; }
}
