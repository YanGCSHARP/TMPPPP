using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.Commands;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;
using MyHotel.Domain.Prototypes;
using MyHotel.Domain.Repositories;

namespace MyHotel.Api.Controllers;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ADMIN API — Управление бронированиями
///  ПАТТЕРН: STATE (Поведенческий #12) — переходы жизненного цикла
///  ПАТТЕРН: COMMAND (Поведенческий #13) — AdminCommand + Invoker
///  ПАТТЕРН: OBSERVER (Поведенческий #11) — публикация событий
///  ПАТТЕРН: PROTOTYPE (Порождающий #5) — реестр шаблонов
/// ══════════════════════════════════════════════════════════════
///
///  Администратор может принудительно переводить бронирование
///  между состояниями (Check-In, Check-Out, Force Cancel).
///  Каждая операция проходит через Command + Invoker для истории.
/// </summary>
[ApiController]
[Route("api/admin/bookings")]
[Authorize(Roles = "Admin")]
public class AdminBookingsController : ControllerBase
{
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;
    private readonly IPaymentGateway _payment;
    private readonly IDomainEventPublisher _events;
    private readonly BookingCommandInvoker _invoker;
    private readonly BookingPrototypeRegistry _prototypes;

    public AdminBookingsController(
        IBookingRepository bookings,
        IRoomRepository rooms,
        IPaymentGateway payment,
        IDomainEventPublisher events,
        BookingCommandInvoker invoker,
        BookingPrototypeRegistry prototypes)
    {
        _bookings = bookings;
        _rooms = rooms;
        _payment = payment;
        _events = events;
        _invoker = invoker;
        _prototypes = prototypes;
    }

    // ── GET /api/admin/bookings ───────────────────────────────
    /// <summary>Получить все бронирования (Admin).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookingConfirmationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var bookings = await _bookings.GetAllAsync(ct);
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

    // ── POST /api/admin/bookings/{id}/check-in ────────────────
    /// <summary>
    /// ПАТТЕРН: STATE — перевести бронирование в состояние CheckedIn.
    /// Допустимый переход: Confirmed → CheckedIn.
    /// Если текущий State не допускает переход — выбросит исключение.
    /// </summary>
    [HttpPost("{id:guid}/check-in")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckIn(Guid id, CancellationToken ct)
    {
        try
        {
            var booking = await _bookings.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException($"Booking {id} not found.");

            // State: Confirmed → CheckedIn
            booking.CheckIn();
            await _bookings.UpdateAsync(booking, ct);

            // Observer: публикуем событие
            var evt = new ReservationConfirmedEvent(booking.Id, booking.CustomerId);
            await _events.PublishAsync(evt, ct);

            return Ok(new { bookingId = id, newStatus = booking.Status.ToString(), message = "Guest checked in." });
        }
        catch (Exception ex) when (ex is InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/admin/bookings/{id}/check-out ───────────────
    /// <summary>
    /// ПАТТЕРН: STATE — перевести бронирование в состояние CheckedOut.
    /// Допустимый переход: CheckedIn → CheckedOut.
    /// </summary>
    [HttpPost("{id:guid}/check-out")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckOut(Guid id, CancellationToken ct)
    {
        try
        {
            var booking = await _bookings.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException($"Booking {id} not found.");

            // State: CheckedIn → CheckedOut
            booking.CheckOut();
            await _bookings.UpdateAsync(booking, ct);

            // Освобождаем номер
            if (booking.Room is not null)
            {
                booking.Room.SetAvailability(true);
                await _rooms.UpdateAsync(booking.Room, ct);
            }

            return Ok(new { bookingId = id, newStatus = booking.Status.ToString(), message = "Guest checked out." });
        }
        catch (Exception ex) when (ex is InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/admin/bookings/{id}/force-cancel ────────────
    /// <summary>
    /// ПАТТЕРН: STATE + COMMAND — принудительная отмена через Command + Invoker.
    /// Администратор может отменить бронирование на любом допустимом этапе.
    /// </summary>
    [HttpPost("{id:guid}/force-cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForceCancel(
        Guid id, [FromBody] ForceCancelDto request, CancellationToken ct)
    {
        try
        {
            // Command: отмена с историей
            var command = new CancelReservationCommand(
                id, request.Reason ?? "Cancelled by admin", _bookings, _rooms, _payment, _events);
            await _invoker.ExecuteAsync(command, ct);

            return Ok(new { bookingId = id, newStatus = "Cancelled", message = "Booking force-cancelled by admin." });
        }
        catch (Exception ex) when (ex is InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/admin/bookings/undo ─────────────────────────
    /// <summary>
    /// ПАТТЕРН: COMMAND — откат последней админской операции.
    /// </summary>
    [HttpPost("undo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Undo(CancellationToken ct)
    {
        try
        {
            if (!_invoker.CanUndo)
                return BadRequest(new { error = "No operations to undo." });
            await _invoker.UndoLastAsync(ct);
            return NoContent();
        }
        catch (Exception ex) when (ex is InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── GET /api/admin/bookings/prototypes ────────────────────
    /// <summary>
    /// ПАТТЕРН: PROTOTYPE — получить список зарегистрированных шаблонов.
    /// </summary>
    [HttpGet("prototypes")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public IActionResult GetPrototypes()
    {
        var names = _prototypes.GetRegisteredNames();
        return Ok(names);
    }
}

// ── DTOs ──────────────────────────────────────────────────────

public class ForceCancelDto
{
    public string? Reason { get; set; }
}
