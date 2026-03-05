namespace MyHotel.Domain.Events;

/// <summary>Бронирование отменено.</summary>
public class ReservationCancelledEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid CustomerId { get; }
    public string Reason { get; }
    public DateTime OccurredOn { get; }

    public ReservationCancelledEvent(Guid bookingId, Guid customerId, string reason = "")
    {
        BookingId = bookingId;
        CustomerId = customerId;
        Reason = reason;
        OccurredOn = DateTime.UtcNow;
    }
}
