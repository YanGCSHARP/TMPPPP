using MyHotel.Domain.Enums;

namespace MyHotel.Application.DTOs;

/// <summary>
/// Входной запрос на создание бронирования.
/// Приходит из API-контроллера в BookingFacade.
/// </summary>
public class BookingRequestDto
{
    public Guid CustomerId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public BookingType Type { get; set; } = BookingType.Standard;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CreditCard;
    public List<string> Extras { get; set; } = new();
    public List<string> SpecialRequests { get; set; } = new();
    public string? PromoCode { get; set; }
}
