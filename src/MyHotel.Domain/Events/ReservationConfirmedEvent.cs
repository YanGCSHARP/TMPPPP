namespace MyHotel.Domain.Events;

/// <summary>Бронирование подтверждено (оплата прошла).</summary>
public class ReservationConfirmedEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid CustomerId { get; }
    public DateTime OccurredOn { get; }

    public ReservationConfirmedEvent(Guid bookingId, Guid customerId)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        OccurredOn = DateTime.UtcNow;
    }
}
