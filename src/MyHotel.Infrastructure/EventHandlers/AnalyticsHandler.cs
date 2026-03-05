using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;

namespace MyHotel.Infrastructure.EventHandlers;

/// <summary>
/// Observer: обновление аналитики / статистики при создании и отмене бронирований.
/// </summary>
public class AnalyticsHandler : IDomainEventHandler<ReservationCreatedEvent>,
                                 IDomainEventHandler<ReservationConfirmedEvent>,
                                 IDomainEventHandler<ReservationCancelledEvent>
{
    private int _totalCreated;
    private int _totalConfirmed;
    private int _totalCancelled;

    public int TotalCreated => _totalCreated;
    public int TotalConfirmed => _totalConfirmed;
    public int TotalCancelled => _totalCancelled;

    public Task HandleAsync(ReservationCreatedEvent @event, CancellationToken ct = default)
    {
        Interlocked.Increment(ref _totalCreated);
        Console.WriteLine($"[ANALYTICS] Reservation created: {@event.BookingId}. Total created: {_totalCreated}");
        return Task.CompletedTask;
    }

    public Task HandleAsync(ReservationConfirmedEvent @event, CancellationToken ct = default)
    {
        Interlocked.Increment(ref _totalConfirmed);
        Console.WriteLine($"[ANALYTICS] Reservation confirmed: {@event.BookingId}. Total confirmed: {_totalConfirmed}");
        return Task.CompletedTask;
    }

    public Task HandleAsync(ReservationCancelledEvent @event, CancellationToken ct = default)
    {
        Interlocked.Increment(ref _totalCancelled);
        Console.WriteLine($"[ANALYTICS] Reservation cancelled: {@event.BookingId}. Total cancelled: {_totalCancelled}");
        return Task.CompletedTask;
    }
}
