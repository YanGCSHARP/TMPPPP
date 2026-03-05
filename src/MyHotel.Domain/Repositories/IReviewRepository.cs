using MyHotel.Domain.Entities;

namespace MyHotel.Domain.Repositories;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Review>> GetByHotelIdAsync(Guid hotelId, CancellationToken ct = default);
    Task<IEnumerable<Review>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task<double> GetAverageRatingAsync(Guid hotelId, CancellationToken ct = default);
    Task AddAsync(Review review, CancellationToken ct = default);
    Task UpdateAsync(Review review, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
