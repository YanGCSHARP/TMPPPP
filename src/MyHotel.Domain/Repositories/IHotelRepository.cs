using MyHotel.Domain.Entities;

namespace MyHotel.Domain.Repositories;

public interface IHotelRepository
{
    Task<Hotel?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Hotel>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<Hotel>> GetByCityAsync(string city, CancellationToken ct = default);
    Task AddAsync(Hotel hotel, CancellationToken ct = default);
    Task UpdateAsync(Hotel hotel, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
