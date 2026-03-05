using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.Decorators;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Api.Controllers;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ADMIN API — Предпросмотр ценообразования
///  ПАТТЕРН: DECORATOR (Структурный #8) — цепочка декораторов цены
///  ПАТТЕРН: STRATEGY (Поведенческий #14) — выбор стратегии расчёта
///  ПАТТЕРН: PROXY (Структурный #10) — кэш доступности
/// ══════════════════════════════════════════════════════════════
///
///  Администратор может:
///    — посмотреть пошаговый расчёт цены через цепочку декораторов
///    — сравнить разные пайплайны (Default vs BaseWithTax)
///    — сбросить кэш доступности номеров (Proxy)
/// </summary>
[ApiController]
[Route("api/admin/pricing")]
[Authorize(Roles = "Admin")]
public class AdminPricingController : ControllerBase
{
    private readonly IRoomPricingService _pricing;
    private readonly IBookingRepository _bookings;
    private readonly IRoomAvailabilityService _availability;

    public AdminPricingController(
        IRoomPricingService pricing,
        IBookingRepository bookings,
        IRoomAvailabilityService availability)
    {
        _pricing = pricing;
        _bookings = bookings;
        _availability = availability;
    }

    // ── POST /api/admin/pricing/preview ───────────────────────
    /// <summary>
    /// ПАТТЕРН: DECORATOR + STRATEGY — пошаговый расчёт цены для бронирования.
    /// Показывает, как каждый декоратор (Seasonal, Loyalty, Tax) модифицирует цену.
    /// </summary>
    [HttpPost("preview")]
    [ProducesResponseType(typeof(PricingPreviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PreviewPricing(
        [FromBody] PricingPreviewRequestDto request, CancellationToken ct)
    {
        try
        {
            var booking = await _bookings.GetByIdAsync(request.BookingId, ct)
                ?? throw new InvalidOperationException($"Booking {request.BookingId} not found.");

            // Strategy: Default pipeline (Base → Seasonal → Loyalty → Tax)
            var defaultPipeline = PricingPipelineFactory.CreateDefault();
            var fullPrice = defaultPipeline.CalculatePrice(booking);

            // Strategy: Minimal pipeline (Base → Tax only)
            var minimalPipeline = PricingPipelineFactory.CreateBaseWithTax();
            var baseWithTaxPrice = minimalPipeline.CalculatePrice(booking);

            // Step-by-step breakdown
            IRoomPricingService baseOnly = new BasePricingService();
            var basePrice = baseOnly.CalculatePrice(booking);

            IRoomPricingService basePlusSeasonal = new SeasonalPricingDecorator(new BasePricingService());
            var afterSeasonal = basePlusSeasonal.CalculatePrice(booking);

            IRoomPricingService basePlusSeasonalPlusLoyalty =
                new LoyaltyDiscountDecorator(new SeasonalPricingDecorator(new BasePricingService()));
            var afterLoyalty = basePlusSeasonalPlusLoyalty.CalculatePrice(booking);

            return Ok(new PricingPreviewDto
            {
                BookingId = booking.Id,
                Nights = booking.Dates.Nights,
                Currency = fullPrice.Currency,
                Steps = new List<PricingStepDto>
                {
                    new() { Step = "1. Base Price (Strategy)", Amount = basePrice.Amount },
                    new() { Step = "2. + Seasonal Decorator", Amount = afterSeasonal.Amount },
                    new() { Step = "3. + Loyalty Decorator", Amount = afterLoyalty.Amount },
                    new() { Step = "4. + Tax Decorator (Final)", Amount = fullPrice.Amount }
                },
                FullPipelineTotal = fullPrice.Amount,
                BaseWithTaxTotal = baseWithTaxPrice.Amount
            });
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/admin/pricing/clear-cache ───────────────────
    /// <summary>
    /// ПАТТЕРН: PROXY — сбросить кэш доступности номеров.
    /// CachedRoomAvailabilityProxy хранит результаты проверок в памяти.
    /// </summary>
    [HttpPost("clear-cache")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ClearAvailabilityCache()
    {
        if (_availability is MyHotel.Infrastructure.Proxies.CachedRoomAvailabilityProxy proxy)
        {
            var countBefore = proxy.CacheCount;
            proxy.ClearCache();
            return Ok(new { message = "Availability cache cleared.", entriesCleared = countBefore });
        }

        return Ok(new { message = "No caching proxy in use." });
    }
}

// ── DTOs ──────────────────────────────────────────────────────

public class PricingPreviewRequestDto
{
    public Guid BookingId { get; set; }
}

public class PricingPreviewDto
{
    public Guid BookingId { get; set; }
    public int Nights { get; set; }
    public string Currency { get; set; } = "";
    public List<PricingStepDto> Steps { get; set; } = new();
    public decimal FullPipelineTotal { get; set; }
    public decimal BaseWithTaxTotal { get; set; }
}

public class PricingStepDto
{
    public string Step { get; set; } = "";
    public decimal Amount { get; set; }
}
