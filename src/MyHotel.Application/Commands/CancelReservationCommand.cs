using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;
using MyHotel.Domain.Repositories;

namespace MyHotel.Application.Commands;

/// <summary>
/// Command: отмена существующего бронирования.
/// UndoAsync восстанавливает бронь (если возможно).
/// </summary>
public class CancelReservationCommand : IBookingCommand
{
    private readonly Guid _bookingId;
    private readonly string _reason;
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;
    private readonly IPaymentGateway _payment;
    private readonly IDomainEventPublisher _events;

    // Для Undo
    private Domain.Enums.BookingStatus _previousStatus;
    private Domain.Entities.Booking? _booking;

    public string CommandName => "CancelReservation";

    public CancelReservationCommand(
        Guid bookingId,
        string reason,
        IBookingRepository bookings,
        IRoomRepository rooms,
        IPaymentGateway payment,
        IDomainEventPublisher events)
    {
        _bookingId = bookingId;
        _reason = reason ?? "Cancelled by user";
        _bookings = bookings;
        _rooms = rooms;
        _payment = payment;
        _events = events;
    }

    public async Task ExecuteAsync(CancellationToken ct = default)
    {
        _booking = await _bookings.GetByIdAsync(_bookingId, ct)
            ?? throw new InvalidOperationException($"Booking {_bookingId} not found.");

        _previousStatus = _booking.Status;

        // State: переход в Cancelled
        _booking.Cancel();
        await _bookings.UpdateAsync(_booking, ct);

        // Освобождаем номер
        if (_booking.Room is not null)
        {
            _booking.Room.SetAvailability(true);
            await _rooms.UpdateAsync(_booking.Room, ct);
        }

        // Observer: публикуем событие
        var evt = new ReservationCancelledEvent(_bookingId, _booking.CustomerId, _reason);
        _booking.AddDomainEvent(evt);
        await _events.PublishAsync(evt, ct);
    }

    public async Task UndoAsync(CancellationToken ct = default)
    {
        if (_booking is null)
            throw new InvalidOperationException("Nothing to undo — command has not been executed.");

        // Примечание: полноценный откат отмены сложен в реальной системе.
        // Здесь — упрощённая демонстрация паттерна Command + Undo.
        Console.WriteLine(
            $"[UNDO] CancelReservation for booking {_bookingId}. " +
            $"Previous status was {_previousStatus}. Manual intervention may be required.");

        await Task.CompletedTask;
    }
}
