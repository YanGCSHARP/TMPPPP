using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Repositories;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Room>> GetByHotelIdAsync(Guid hotelId, CancellationToken ct = default);
    Task<IEnumerable<Room>> GetAvailableAsync(Guid hotelId, DateTime checkIn, DateTime checkOut, CancellationToken ct = default);
    Task<IEnumerable<Room>> GetByCategoryAsync(Guid hotelId, RoomCategory category, CancellationToken ct = default);
    Task AddAsync(Room room, CancellationToken ct = default);
    Task UpdateAsync(Room room, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
