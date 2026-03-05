using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Domain.Singleton;

namespace MyHotel.Api.Controllers;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ADMIN API — Управление глобальной конфигурацией отеля
///  ПАТТЕРН: SINGLETON (Порождающий #1)
/// ══════════════════════════════════════════════════════════════
///
///  HotelConfigurationManager.Instance — единственный экземпляр
///  настроек отельной сети. Этот контроллер позволяет администратору
///  просматривать и изменять настройки в рантайме.
/// </summary>
[ApiController]
[Route("api/admin/config")]
[Authorize(Roles = "Admin")]
public class AdminConfigController : ControllerBase
{
    // ── GET /api/admin/config ─────────────────────────────────
    /// <summary>
    /// Получить текущую конфигурацию отеля (Singleton).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HotelConfigDto), StatusCodes.Status200OK)]
    public IActionResult GetConfig()
    {
        var config = HotelConfigurationManager.Instance;
        return Ok(new HotelConfigDto
        {
            HotelChainName = config.HotelChainName,
            DefaultCurrency = config.DefaultCurrency,
            TaxRate = config.TaxRate,
            TimeZoneId = config.TimeZoneId,
            MaxBookingDays = config.MaxBookingDays,
            MaxGuestsPerRoom = config.MaxGuestsPerRoom
        });
    }

    // ── PUT /api/admin/config ─────────────────────────────────
    /// <summary>
    /// Обновить глобальную конфигурацию (Singleton — мутация единственного экземпляра).
    /// </summary>
    [HttpPut]
    [ProducesResponseType(typeof(HotelConfigDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult UpdateConfig([FromBody] UpdateConfigRequestDto request)
    {
        try
        {
            var config = HotelConfigurationManager.Instance;

            config.Configure(c =>
            {
                if (!string.IsNullOrWhiteSpace(request.HotelChainName))
                    c.SetHotelChainName(request.HotelChainName);
                if (!string.IsNullOrWhiteSpace(request.DefaultCurrency))
                    c.SetDefaultCurrency(request.DefaultCurrency);
                if (request.TaxRate.HasValue)
                    c.SetTaxRate(request.TaxRate.Value);
                if (!string.IsNullOrWhiteSpace(request.TimeZoneId))
                    c.SetTimeZoneId(request.TimeZoneId);
                if (request.MaxBookingDays.HasValue)
                    c.SetMaxBookingDays(request.MaxBookingDays.Value);
                if (request.MaxGuestsPerRoom.HasValue)
                    c.SetMaxGuestsPerRoom(request.MaxGuestsPerRoom.Value);
            });

            return Ok(new HotelConfigDto
            {
                HotelChainName = config.HotelChainName,
                DefaultCurrency = config.DefaultCurrency,
                TaxRate = config.TaxRate,
                TimeZoneId = config.TimeZoneId,
                MaxBookingDays = config.MaxBookingDays,
                MaxGuestsPerRoom = config.MaxGuestsPerRoom
            });
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

// ── DTOs ──────────────────────────────────────────────────────

public class HotelConfigDto
{
    public string HotelChainName { get; set; } = "";
    public string DefaultCurrency { get; set; } = "";
    public decimal TaxRate { get; set; }
    public string TimeZoneId { get; set; } = "";
    public int MaxBookingDays { get; set; }
    public int MaxGuestsPerRoom { get; set; }
}

public class UpdateConfigRequestDto
{
    public string? HotelChainName { get; set; }
    public string? DefaultCurrency { get; set; }
    public decimal? TaxRate { get; set; }
    public string? TimeZoneId { get; set; }
    public int? MaxBookingDays { get; set; }
    public int? MaxGuestsPerRoom { get; set; }
}
