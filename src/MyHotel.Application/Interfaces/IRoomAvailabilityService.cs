using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// Проверка доступности номера (реализуется через Proxy в Infrastructure).
/// </summary>
public interface IRoomAvailabilityService
{
    Task<bool> IsAvailableAsync(
        Guid hotelId,
        Guid roomId,
        DateRange dates,
        CancellationToken ct = default);
}
