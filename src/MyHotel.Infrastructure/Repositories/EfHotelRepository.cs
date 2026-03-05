using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfHotelRepository : IHotelRepository
{
    private readonly MyHotelDbContext _db;

    public EfHotelRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Hotel?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Hotels
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == id, ct);

    public async Task<IEnumerable<Hotel>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Hotels.OrderBy(h => h.Name).ToListAsync(ct);

    public async Task<IEnumerable<Hotel>> GetByCityAsync(
        string city, CancellationToken ct = default) =>
        await _db.Hotels
            .Include(h => h.Rooms)
            .Where(h => h.City == city)
            .ToListAsync(ct);

    public async Task AddAsync(Hotel hotel, CancellationToken ct = default)
    {
        await _db.Hotels.AddAsync(hotel, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Hotel hotel, CancellationToken ct = default)
    {
        _db.Hotels.Update(hotel);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var hotel = await _db.Hotels.FindAsync(new object[] { id }, ct);
        if (hotel is not null)
        {
            _db.Hotels.Remove(hotel);
            await _db.SaveChangesAsync(ct);
        }
    }
}
