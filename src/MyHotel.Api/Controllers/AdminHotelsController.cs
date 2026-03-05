using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;

namespace MyHotel.Api.Controllers;

/// <summary>
/// ADMIN API — Управление отелями (CRUD)
/// Доступно только пользователям с ролью Admin.
/// </summary>
[ApiController]
[Route("api/admin/hotels")]
[Authorize(Roles = "Admin")]
public class AdminHotelsController : ControllerBase
{
    private readonly IHotelRepository _hotels;

    public AdminHotelsController(IHotelRepository hotels) => _hotels = hotels;

    // ── GET /api/admin/hotels ────────────────────────────────
    /// <summary>Получить список всех отелей (для административной панели).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AdminHotelDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var hotels = await _hotels.GetAllAsync(ct);
        var dtos = hotels.Select(h => new AdminHotelDto(
            h.Id, h.Name, h.City, h.Country, h.StarRating, h.Description, h.Address));
        return Ok(dtos);
    }

    // ── GET /api/admin/hotels/{id} ───────────────────────────
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminHotelDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var h = await _hotels.GetByIdAsync(id, ct);
        if (h is null) return NotFound(new { error = $"Hotel {id} not found." });
        return Ok(new AdminHotelDto(h.Id, h.Name, h.City, h.Country, h.StarRating, h.Description, h.Address));
    }

    // ── POST /api/admin/hotels ───────────────────────────────
    /// <summary>Создать новый отель.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AdminHotelDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateAdminHotelRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { error = "Name is required." });
        if (string.IsNullOrWhiteSpace(request.City))
            return BadRequest(new { error = "City is required." });
        if (string.IsNullOrWhiteSpace(request.Country))
            return BadRequest(new { error = "Country is required." });

        var starRating = request.StarRating is >= 1 and <= 5 ? request.StarRating : 3;

        var hotel = new Hotel(
            request.Name.Trim(),
            request.Address?.Trim() ?? request.City.Trim(),
            request.City.Trim(),
            request.Country.Trim(),
            starRating,
            request.Description?.Trim() ?? string.Empty);

        await _hotels.AddAsync(hotel, ct);

        var dto = new AdminHotelDto(
            hotel.Id, hotel.Name, hotel.City, hotel.Country,
            hotel.StarRating, hotel.Description, hotel.Address);

        return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, dto);
    }

    // ── PUT /api/admin/hotels/{id} ───────────────────────────
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] CreateAdminHotelRequest request, CancellationToken ct)
    {
        var hotel = await _hotels.GetByIdAsync(id, ct);
        if (hotel is null) return NotFound(new { error = $"Hotel {id} not found." });

        await _hotels.UpdateAsync(hotel, ct);
        return NoContent();
    }

    // ── DELETE /api/admin/hotels/{id} ────────────────────────
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var hotel = await _hotels.GetByIdAsync(id, ct);
        if (hotel is null) return NotFound(new { error = $"Hotel {id} not found." });
        await _hotels.DeleteAsync(id, ct);
        return NoContent();
    }
}

// ── DTOs ──────────────────────────────────────────────────────
public record AdminHotelDto(
    Guid HotelId,
    string Name,
    string City,
    string Country,
    int StarRating,
    string Description,
    string Address);

public record CreateAdminHotelRequest(
    string Name,
    string City,
    string Country,
    string? Address,
    string? Description,
    int StarRating = 3);
