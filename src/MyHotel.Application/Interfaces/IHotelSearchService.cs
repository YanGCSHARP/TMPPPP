using MyHotel.Application.DTOs;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// Сервис поиска отелей и получения деталей.
/// Реализация — в Infrastructure (EF Core запросы).
/// </summary>
public interface IHotelSearchService
{
    Task<IEnumerable<HotelSearchResultDto>> SearchAsync(HotelSearchRequestDto request, CancellationToken ct = default);
    Task<HotelDetailsDto?> GetDetailsAsync(Guid hotelId, CancellationToken ct = default);
}
