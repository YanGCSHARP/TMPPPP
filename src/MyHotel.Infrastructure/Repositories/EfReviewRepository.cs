using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfReviewRepository : IReviewRepository
{
    private readonly MyHotelDbContext _db;

    public EfReviewRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Review?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Reviews.Include(r => r.Customer).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IEnumerable<Review>> GetByHotelIdAsync(
        Guid hotelId, CancellationToken ct = default) =>
        await _db.Reviews
            .Include(r => r.Customer)
            .Where(r => r.HotelId == hotelId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Review>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken ct = default) =>
        await _db.Reviews
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<double> GetAverageRatingAsync(
        Guid hotelId, CancellationToken ct = default)
    {
        var avg = await _db.Reviews
            .Where(r => r.HotelId == hotelId)
            .Select(r => (double?)r.Rating)
            .AverageAsync(ct);
        return avg ?? 0;
    }

    public async Task AddAsync(Review review, CancellationToken ct = default)
    {
        await _db.Reviews.AddAsync(review, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Review review, CancellationToken ct = default)
    {
        _db.Reviews.Update(review);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var review = await _db.Reviews.FindAsync(new object[] { id }, ct);
        if (review is not null)
        {
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync(ct);
        }
    }
}
