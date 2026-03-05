using MyHotel.Application.Interfaces;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Infrastructure.Services;

/// <summary>
/// Реальная проверка доступности номера — обращается к репозиторию (тяжёлый запрос к БД).
/// </summary>
public class RoomAvailabilityService : IRoomAvailabilityService
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;

    public RoomAvailabilityService(IRoomRepository rooms, IBookingRepository bookings)
    {
        _rooms = rooms;
        _bookings = bookings;
    }

    public async Task<bool> IsAvailableAsync(
        Guid hotelId, Guid roomId, DateRange dates,
        CancellationToken ct = default)
    {
        // 1. Проверяем, что номер существует и активен
        var room = await _rooms.GetByIdAsync(roomId, ct);
        if (room is null || !room.IsAvailable || room.HotelId != hotelId)
            return false;

        // 2. Проверяем пересечение с существующими бронированиями
        var existingBookings = await _bookings.GetByRoomIdAsync(roomId, ct);
        foreach (var booking in existingBookings)
        {
            if (booking.Status is Domain.Enums.BookingStatus.Cancelled
                or Domain.Enums.BookingStatus.CheckedOut)
                continue;

            if (booking.Dates.Overlaps(dates))
                return false;
        }

        return true;
    }
}
