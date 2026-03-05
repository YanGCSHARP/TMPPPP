using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Payment>> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default);
    Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status, CancellationToken ct = default);
    Task AddAsync(Payment payment, CancellationToken ct = default);
    Task UpdateAsync(Payment payment, CancellationToken ct = default);
}
