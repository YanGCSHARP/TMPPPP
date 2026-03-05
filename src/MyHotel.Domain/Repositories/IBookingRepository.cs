using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task UpdateAsync(Booking booking, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
