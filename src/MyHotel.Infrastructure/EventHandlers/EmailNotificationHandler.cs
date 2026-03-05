using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;

namespace MyHotel.Infrastructure.EventHandlers;

/// <summary>
/// Observer: отправка email при подтверждении брони.
/// </summary>
public class EmailNotificationHandler : IDomainEventHandler<ReservationConfirmedEvent>,
                                        IDomainEventHandler<ReservationCancelledEvent>
{
    private readonly List<string> _sentEmails = new();

    /// <summary>Лог отправленных email (для тестов / диагностики).</summary>
    public IReadOnlyList<string> SentEmails => _sentEmails.AsReadOnly();

    public Task HandleAsync(ReservationConfirmedEvent @event, CancellationToken ct = default)
    {
        var message = $"[EMAIL] Booking {@event.BookingId} confirmed for customer {@event.CustomerId} at {@event.OccurredOn:u}";
        _sentEmails.Add(message);
        Console.WriteLine(message);
        return Task.CompletedTask;
    }

    public Task HandleAsync(ReservationCancelledEvent @event, CancellationToken ct = default)
    {
        var message = $"[EMAIL] Booking {@event.BookingId} cancelled for customer {@event.CustomerId}. Reason: {@event.Reason}";
        _sentEmails.Add(message);
        Console.WriteLine(message);
        return Task.CompletedTask;
    }
}
