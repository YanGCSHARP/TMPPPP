using MyHotel.Application.Interfaces;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Commands;

/// <summary>
/// Command: изменение дат существующего бронирования.
/// UndoAsync возвращает старые даты.
/// </summary>
public class ModifyReservationDatesCommand : IBookingCommand
{
    private readonly Guid _bookingId;
    private readonly DateRange _newDates;
    private readonly IBookingRepository _bookings;
    private readonly IRoomAvailabilityService _availability;
    private readonly IRoomPricingService _pricing;

    // Для Undo
    private DateRange? _previousDates;
    private Money? _previousPrice;
    private Domain.Entities.Booking? _booking;

    public string CommandName => "ModifyReservationDates";

    public ModifyReservationDatesCommand(
        Guid bookingId,
        DateRange newDates,
        IBookingRepository bookings,
        IRoomAvailabilityService availability,
        IRoomPricingService pricing)
    {
        _bookingId = bookingId;
        _newDates = newDates ?? throw new ArgumentNullException(nameof(newDates));
        _bookings = bookings;
        _availability = availability;
        _pricing = pricing;
    }

    public async Task ExecuteAsync(CancellationToken ct = default)
    {
        _booking = await _bookings.GetByIdAsync(_bookingId, ct)
            ?? throw new InvalidOperationException($"Booking {_bookingId} not found.");

        // Запоминаем предыдущее состояние для Undo
        _previousDates = _booking.Dates;
        _previousPrice = _booking.TotalPrice;

        // Проверяем доступность на новые даты
        var isAvailable = await _availability.IsAvailableAsync(
            _booking.Room!.HotelId, _booking.RoomId, _newDates, ct);

        if (!isAvailable)
            throw new InvalidOperationException(
                $"Room is not available for the new dates {_newDates}.");

        // Обновляем даты
        _booking.UpdateDates(_newDates);

        // Пересчитываем цену
        var newPrice = _pricing.CalculatePrice(_booking);
        _booking.SetTotalPrice(newPrice);

        await _bookings.UpdateAsync(_booking, ct);
    }

    public async Task UndoAsync(CancellationToken ct = default)
    {
        if (_booking is null || _previousDates is null || _previousPrice is null)
            throw new InvalidOperationException("Nothing to undo — command has not been executed.");

        _booking.UpdateDates(_previousDates);
        _booking.SetTotalPrice(_previousPrice);
        await _bookings.UpdateAsync(_booking, ct);
    }
}
