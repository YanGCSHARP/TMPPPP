using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;

namespace MyHotel.Api.Controllers;

/// <summary>
/// Поиск отелей и получение деталей.
/// Публичные эндпоинты (не требуют авторизации).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IHotelSearchService _search;

    public HotelsController(IHotelSearchService search) => _search = search;

    /// <summary>GET /api/hotels/search — поиск отелей по фильтрам.</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<HotelSearchResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] HotelSearchRequestDto request, CancellationToken ct)
    {
        var results = await _search.SearchAsync(request, ct);
        return Ok(results);
    }

    /// <summary>GET /api/hotels/{id} — детальная информация по отелю (комнаты, рейтинг).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(HotelDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetails(Guid id, CancellationToken ct)
    {
        var result = await _search.GetDetailsAsync(id, ct);
        if (result is null)
            return NotFound(new { error = $"Hotel {id} not found." });
        return Ok(result);
    }
}
