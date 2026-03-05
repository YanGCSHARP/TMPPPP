using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfPaymentRepository : IPaymentRepository
{
    private readonly MyHotelDbContext _db;

    public EfPaymentRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IEnumerable<Payment>> GetByBookingIdAsync(
        Guid bookingId, CancellationToken ct = default) =>
        await _db.Payments
            .Where(p => p.BookingId == bookingId)
            .OrderByDescending(p => p.TransactionDate)
            .ToListAsync(ct);

    public async Task<IEnumerable<Payment>> GetByStatusAsync(
        PaymentStatus status, CancellationToken ct = default) =>
        await _db.Payments
            .Where(p => p.Status == status)
            .ToListAsync(ct);

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
    {
        await _db.Payments.AddAsync(payment, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Payment payment, CancellationToken ct = default)
    {
        _db.Payments.Update(payment);
        await _db.SaveChangesAsync(ct);
    }
}
