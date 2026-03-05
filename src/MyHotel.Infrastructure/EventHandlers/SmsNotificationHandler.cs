using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;

namespace MyHotel.Infrastructure.EventHandlers;

/// <summary>
/// Observer: отправка SMS при подтверждении/отмене брони.
/// </summary>
public class SmsNotificationHandler : IDomainEventHandler<ReservationConfirmedEvent>,
                                       IDomainEventHandler<ReservationCancelledEvent>
{
    private readonly List<string> _sentMessages = new();

    /// <summary>Лог SMS (для тестов / диагностики).</summary>
    public IReadOnlyList<string> SentMessages => _sentMessages.AsReadOnly();

    public Task HandleAsync(ReservationConfirmedEvent @event, CancellationToken ct = default)
    {
        var message = $"[SMS] Booking {@event.BookingId} confirmed. Welcome!";
        _sentMessages.Add(message);
        Console.WriteLine(message);
        return Task.CompletedTask;
    }

    public Task HandleAsync(ReservationCancelledEvent @event, CancellationToken ct = default)
    {
        var message = $"[SMS] Booking {@event.BookingId} has been cancelled.";
        _sentMessages.Add(message);
        Console.WriteLine(message);
        return Task.CompletedTask;
    }
}
