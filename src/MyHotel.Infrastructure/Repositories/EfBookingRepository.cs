using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfBookingRepository : IBookingRepository
{
    private readonly MyHotelDbContext _db;

    public EfBookingRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IEnumerable<Booking>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Booking>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Room)
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Booking>> GetByRoomIdAsync(
        Guid roomId, CancellationToken ct = default) =>
        await _db.Bookings
            .Where(b => b.RoomId == roomId)
            .ToListAsync(ct);

    public async Task<IEnumerable<Booking>> GetByStatusAsync(
        BookingStatus status, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .Where(b => b.Status == status)
            .ToListAsync(ct);

    public async Task<IEnumerable<Booking>> GetByDateRangeAsync(
        DateTime from, DateTime to, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .Where(b => b.Dates.CheckIn >= from && b.Dates.CheckOut <= to)
            .OrderBy(b => b.Dates.CheckIn)
            .ToListAsync(ct);

    public async Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        await _db.Bookings.AddAsync(booking, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Booking booking, CancellationToken ct = default)
    {
        _db.Bookings.Update(booking);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FindAsync(new object[] { id }, ct);
        if (booking is not null)
        {
            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync(ct);
        }
    }
}
