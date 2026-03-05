using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfRoomRepository : IRoomRepository
{
    private readonly MyHotelDbContext _db;

    public EfRoomRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Rooms.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IEnumerable<Room>> GetByHotelIdAsync(
        Guid hotelId, CancellationToken ct = default) =>
        await _db.Rooms
            .Where(r => r.HotelId == hotelId)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync(ct);

    public async Task<IEnumerable<Room>> GetAvailableAsync(
        Guid hotelId, DateTime checkIn, DateTime checkOut,
        CancellationToken ct = default) =>
        await _db.Rooms
            .Where(r => r.HotelId == hotelId && r.IsAvailable)
            .Where(r => !_db.Bookings.Any(b =>
                b.RoomId == r.Id
                && b.Status != BookingStatus.Cancelled
                && b.Status != BookingStatus.CheckedOut
                && b.Dates.CheckIn < checkOut
                && b.Dates.CheckOut > checkIn))
            .ToListAsync(ct);

    public async Task<IEnumerable<Room>> GetByCategoryAsync(
        Guid hotelId, RoomCategory category,
        CancellationToken ct = default) =>
        await _db.Rooms
            .Where(r => r.HotelId == hotelId && r.Category == category)
            .ToListAsync(ct);

    public async Task AddAsync(Room room, CancellationToken ct = default)
    {
        await _db.Rooms.AddAsync(room, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Room room, CancellationToken ct = default)
    {
        _db.Rooms.Update(room);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, ct);
        if (room is not null)
        {
            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync(ct);
        }
    }
}
