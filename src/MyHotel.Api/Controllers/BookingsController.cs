using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.DTOs;
using MyHotel.Application.Facades;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Api.Controllers;

/// <summary>
/// REST API для операций с бронированиями.
/// Делегирует всю бизнес-логику BookingFacade (паттерн Facade).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingFacade _facade;
    private readonly IBookingRepository _bookings;

    public BookingsController(BookingFacade facade, IBookingRepository bookings)
    {
        _facade = facade;
        _bookings = bookings;
    }

    // ── GET /api/bookings/my ──────────────────────────────────
    /// <summary>Получить бронирования текущего пользователя.</summary>
    [HttpGet("my")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(IEnumerable<BookingConfirmationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMy(CancellationToken ct)
    {
        var customerIdClaim = User.FindFirst("customerId")?.Value;
        if (customerIdClaim is null || !Guid.TryParse(customerIdClaim, out var customerId))
            return Ok(Array.Empty<BookingConfirmationDto>());

        var bookings = await _bookings.GetByCustomerIdAsync(customerId, ct);
        var dtos = bookings.Select(b => new BookingConfirmationDto
        {
            BookingId = b.Id,
            CustomerId = b.CustomerId,
            RoomId = b.RoomId,
            CheckIn = b.Dates.CheckIn,
            CheckOut = b.Dates.CheckOut,
            Nights = b.Dates.Nights,
            NumberOfGuests = b.NumberOfGuests,
            TotalPrice = b.TotalPrice.Amount,
            Currency = b.TotalPrice.Currency,
            Status = b.Status,
            Type = b.Type,
            DiscountPercent = b.DiscountPercent,
            Extras = b.Extras.ToList(),
            CreatedAt = b.CreatedAt
        });

        return Ok(dtos);
    }

    // ── GET /api/bookings/{id} ────────────────────────────────
    /// <summary>Получить данные бронирования по Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookingConfirmationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var booking = await _bookings.GetByIdAsync(id, ct);
        if (booking is null)
            return NotFound(new { error = $"Booking {id} not found." });

        var dto = new BookingConfirmationDto
        {
            BookingId = booking.Id,
            CustomerId = booking.CustomerId,
            RoomId = booking.RoomId,
            CheckIn = booking.Dates.CheckIn,
            CheckOut = booking.Dates.CheckOut,
            Nights = booking.Dates.Nights,
            NumberOfGuests = booking.NumberOfGuests,
            TotalPrice = booking.TotalPrice.Amount,
            Currency = booking.TotalPrice.Currency,
            Status = booking.Status,
            Type = booking.Type,
            DiscountPercent = booking.DiscountPercent,
            Extras = booking.Extras.ToList(),
            CreatedAt = booking.CreatedAt
        };

        return Ok(dto);
    }

    // ── POST /api/bookings ────────────────────────────────────
    /// <summary>
    /// Создать бронирование через Template Method (online / walk-in).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(BookingConfirmationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] BookingRequestDto request, CancellationToken ct)
    {
        try
        {
            var result = await _facade.CreateBookingAsync(request, ct);
            return CreatedAtAction(nameof(GetById),
                new { id = result.BookingId }, result);
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/command ────────────────────────────
    /// <summary>
    /// Создать бронирование через Command + Invoker (с историей / Undo).
    /// </summary>
    [HttpPost("command")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(BookingConfirmationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateViaCommand(
        [FromBody] BookingRequestDto request, CancellationToken ct)
    {
        try
        {
            var result = await _facade.CreateBookingViaCommandAsync(request, ct);
            return CreatedAtAction(nameof(GetById),
                new { id = result.BookingId }, result);
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/{id}/cancel ────────────────────────
    /// <summary>Отменить бронирование (Command: CancelReservation).</summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancel(
        Guid id, [FromBody] CancelBookingRequestDto request, CancellationToken ct)
    {
        try
        {
            await _facade.CancelBookingAsync(id, request.Reason, ct);
            return NoContent();
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/{id}/modify-dates ──────────────────
    /// <summary>Изменить даты бронирования (Command: ModifyReservationDates).</summary>
    [HttpPost("{id:guid}/modify-dates")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ModifyDates(
        Guid id, [FromBody] ModifyDatesRequestDto request, CancellationToken ct)
    {
        try
        {
            var newDates = new DateRange(request.NewCheckIn, request.NewCheckOut);
            await _facade.ModifyBookingDatesAsync(id, newDates, ct);
            return NoContent();
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/undo ───────────────────────────────
    /// <summary>Откатить последнюю операцию (Command + Invoker Undo).</summary>
    [HttpPost("undo")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Undo(CancellationToken ct)
    {
        try
        {
            if (!_facade.CanUndo)
                return BadRequest(new { error = "No operations to undo." });

            await _facade.UndoLastOperationAsync(ct);
            return NoContent();
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/{id}/repeat ────────────────────────
    /// <summary>
    /// ПАТТЕРН: PROTOTYPE — повторить существующее бронирование с новыми датами.
    /// Клонирует оригинал через IPrototype.CloneWithNewDates().
    /// </summary>
    [HttpPost("{id:guid}/repeat")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(BookingConfirmationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RepeatBooking(
        Guid id, [FromBody] RepeatBookingRequestDto request, CancellationToken ct)
    {
        try
        {
            var result = await _facade.RepeatBookingAsync(
                id, request.NewCheckIn, request.NewCheckOut, ct);
            return CreatedAtAction(nameof(GetById),
                new { id = result.BookingId }, result);
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/bookings/factory ────────────────────────────
    /// <summary>
    /// ПАТТЕРН: FACTORY METHOD — создать бронирование через BookingFactory.
    /// Тип (Standard/Group/Corporate) определяет конкретную фабрику.
    /// </summary>
    [HttpPost("factory")]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(BookingConfirmationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateViaFactory(
        [FromBody] BookingRequestDto request, CancellationToken ct)
    {
        try
        {
            var result = await _facade.CreateBookingViaFactoryAsync(request, ct);
            return CreatedAtAction(nameof(GetById),
                new { id = result.BookingId }, result);
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
