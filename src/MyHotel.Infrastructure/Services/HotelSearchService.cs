using Microsoft.EntityFrameworkCore;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Enums;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Services;

/// <summary>
/// Реализация поиска отелей и получения деталей через EF Core.
/// </summary>
public class HotelSearchService : IHotelSearchService
{
    private readonly MyHotelDbContext _db;

    public HotelSearchService(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<IEnumerable<HotelSearchResultDto>> SearchAsync(
        HotelSearchRequestDto request, CancellationToken ct = default)
    {
        var query = _db.Hotels
            .Include(h => h.Rooms)
            .AsQueryable();

        // Фильтр по городу
        if (!string.IsNullOrWhiteSpace(request.City))
            query = query.Where(h => h.City.ToLower().Contains(request.City.ToLower()));

        // Фильтр по звёздам
        if (request.MinStars.HasValue)
            query = query.Where(h => h.StarRating >= request.MinStars.Value);
        if (request.MaxStars.HasValue)
            query = query.Where(h => h.StarRating <= request.MaxStars.Value);

        var hotels = await query.ToListAsync(ct);

        var results = new List<HotelSearchResultDto>();
        foreach (var hotel in hotels)
        {
            var rooms = hotel.Rooms;

            // Фильтр комнат по гостям
            var availableRooms = rooms
                .Where(r => r.IsAvailable)
                .Where(r => !request.Guests.HasValue || r.MaxOccupancy >= request.Guests.Value)
                .ToList();

            // Фильтр по цене
            if (request.MinPrice.HasValue)
                availableRooms = availableRooms
                    .Where(r => r.BasePrice.Amount >= request.MinPrice.Value).ToList();
            if (request.MaxPrice.HasValue)
                availableRooms = availableRooms
                    .Where(r => r.BasePrice.Amount <= request.MaxPrice.Value).ToList();

            // Если даты указаны — исключаем забронированные номера
            if (request.CheckIn.HasValue && request.CheckOut.HasValue)
            {
                var checkIn = request.CheckIn.Value;
                var checkOut = request.CheckOut.Value;

                var bookedRoomIds = await _db.Bookings
                    .Where(b => b.Status != BookingStatus.Cancelled
                                && b.Status != BookingStatus.CheckedOut)
                    .Where(b => availableRooms.Select(r => r.Id).Contains(b.RoomId))
                    .Where(b => b.Dates.CheckIn < checkOut && b.Dates.CheckOut > checkIn)
                    .Select(b => b.RoomId)
                    .ToListAsync(ct);

                availableRooms = availableRooms
                    .Where(r => !bookedRoomIds.Contains(r.Id)).ToList();
            }

            if (availableRooms.Count == 0 && (request.CheckIn.HasValue || request.Guests.HasValue))
                continue; // Пропускаем отели без доступных номеров

            // Средний рейтинг из отзывов
            var reviews = await _db.Reviews
                .Where(r => r.HotelId == hotel.Id)
                .ToListAsync(ct);

            var minPrice = availableRooms.Any()
                ? availableRooms.Min(r => r.BasePrice.Amount)
                : rooms.Any() ? rooms.Min(r => r.BasePrice.Amount) : 0;
            var currency = rooms.FirstOrDefault()?.BasePrice.Currency ?? "USD";

            results.Add(new HotelSearchResultDto
            {
                HotelId = hotel.Id,
                Name = hotel.Name,
                City = hotel.City,
                Country = hotel.Country,
                StarRating = hotel.StarRating,
                Description = hotel.Description,
                MinPricePerNight = minPrice,
                Currency = currency,
                AvailableRoomsCount = availableRooms.Count,
                AverageReviewRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                ReviewCount = reviews.Count
            });
        }

        return results.OrderByDescending(r => r.AverageReviewRating);
    }

    public async Task<HotelDetailsDto?> GetDetailsAsync(
        Guid hotelId, CancellationToken ct = default)
    {
        var hotel = await _db.Hotels
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == hotelId, ct);

        if (hotel is null)
            return null;

        var reviews = await _db.Reviews
            .Where(r => r.HotelId == hotelId)
            .ToListAsync(ct);

        return new HotelDetailsDto
        {
            HotelId = hotel.Id,
            Name = hotel.Name,
            Address = hotel.Address,
            City = hotel.City,
            Country = hotel.Country,
            StarRating = hotel.StarRating,
            Description = hotel.Description,
            AverageReviewRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
            ReviewCount = reviews.Count,
            Rooms = hotel.Rooms.Select(r => new RoomDto
            {
                RoomId = r.Id,
                RoomNumber = r.RoomNumber,
                Floor = r.Floor,
                Category = r.Category.ToString(),
                Description = r.Description,
                PricePerNight = r.BasePrice.Amount,
                Currency = r.BasePrice.Currency,
                MaxOccupancy = r.MaxOccupancy,
                IsAvailable = r.IsAvailable,
                Amenities = r.Amenities.ToList()
            }).ToList()
        };
    }
}
