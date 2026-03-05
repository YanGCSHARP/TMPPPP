using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;

namespace MyHotel.Infrastructure.EventHandlers;

/// <summary>
/// Observer: обновление инвентаря номеров (доступность) при событиях бронирования.
/// </summary>
public class InventoryUpdateHandler : IDomainEventHandler<ReservationConfirmedEvent>,
                                       IDomainEventHandler<ReservationCancelledEvent>
{
    private readonly List<string> _updates = new();

    /// <summary>Лог обновлений инвентаря (для отладки).</summary>
    public IReadOnlyList<string> Updates => _updates.AsReadOnly();

    public Task HandleAsync(ReservationConfirmedEvent @event, CancellationToken ct = default)
    {
        var msg = $"[INVENTORY] Room reserved for booking {@event.BookingId} — marking unavailable";
        _updates.Add(msg);
        Console.WriteLine(msg);
        return Task.CompletedTask;
    }

    public Task HandleAsync(ReservationCancelledEvent @event, CancellationToken ct = default)
    {
        var msg = $"[INVENTORY] Booking {@event.BookingId} cancelled — releasing room back to inventory";
        _updates.Add(msg);
        Console.WriteLine(msg);
        return Task.CompletedTask;
    }
}
