namespace MyHotel.Domain.Events;

/// <summary>Бронирование создано.</summary>
public class ReservationCreatedEvent : IDomainEvent
{
    public Guid BookingId { get; }
    public Guid CustomerId { get; }
    public Guid RoomId { get; }
    public DateTime OccurredOn { get; }

    public ReservationCreatedEvent(Guid bookingId, Guid customerId, Guid roomId)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        RoomId = roomId;
        OccurredOn = DateTime.UtcNow;
    }
}
