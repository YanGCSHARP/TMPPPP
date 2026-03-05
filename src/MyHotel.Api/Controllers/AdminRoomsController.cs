using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Domain.Composite;
using MyHotel.Domain.Factories;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Api.Controllers;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ADMIN API — Управление номерами и пакетами
///  ПАТТЕРН: ABSTRACT FACTORY (Порождающий #3)
///  ПАТТЕРН: COMPOSITE (Структурный #9)
/// ══════════════════════════════════════════════════════════════
///
///  Abstract Factory: LuxuryRoomFactory / BudgetRoomFactory создают
///  согласованные семейства (Room + PricingPolicy + CancellationPolicy).
///
///  Composite: RoomPackageComponent объединяет SingleRoomComponent
///  и ServiceComponent'ы в единую древовидную структуру.
/// </summary>
[ApiController]
[Route("api/admin/rooms")]
[Authorize(Roles = "Admin")]
public class AdminRoomsController : ControllerBase
{
    private readonly IRoomRepository _rooms;
    private readonly IRoomFactory _luxuryFactory;
    private readonly IRoomFactory _budgetFactory;

    public AdminRoomsController(
        IRoomRepository rooms,
        [FromKeyedServices("luxury")] IRoomFactory luxuryFactory,
        [FromKeyedServices("budget")] IRoomFactory budgetFactory)
    {
        _rooms = rooms;
        _luxuryFactory = luxuryFactory;
        _budgetFactory = budgetFactory;
    }

    // ── POST /api/admin/rooms/create ──────────────────────────
    /// <summary>
    /// ПАТТЕРН: ABSTRACT FACTORY — создать номер через конкретную фабрику.
    /// Фабрика (luxury / budget) порождает Room с предустановленными
    /// удобствами, PricingPolicy и CancellationPolicy.
    /// </summary>
    [HttpPost("create")]
    [ProducesResponseType(typeof(RoomCreatedDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRoom(
        [FromBody] CreateRoomRequestDto request, CancellationToken ct)
    {
        try
        {
            // Abstract Factory: выбор фабрики по категории
            IRoomFactory factory = request.Category?.ToLowerInvariant() switch
            {
                "luxury" => _luxuryFactory,
                "budget" => _budgetFactory,
                _ => _budgetFactory // default
            };

            // Фабрика создаёт Room + PricingPolicy + CancellationPolicy
            var package = factory.CreateRoomPackage(request.HotelId, request.RoomNumber, request.Floor);

            await _rooms.AddAsync(package.Room, ct);

            return Created($"/api/admin/rooms/{package.Room.Id}", new RoomCreatedDto
            {
                RoomId = package.Room.Id,
                RoomNumber = package.Room.RoomNumber,
                Category = package.Room.Category.ToString(),
                Floor = package.Room.Floor,
                BasePrice = package.Room.BasePrice.Amount,
                Currency = package.Room.BasePrice.Currency,
                PricingPolicy = package.PricingPolicy.PolicyName,
                CancellationPolicy = package.CancellationPolicy.PolicyDescription,
                Amenities = package.Room.Amenities.ToList(),
                Description = package.Room.Description
            });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── POST /api/admin/rooms/package ─────────────────────────
    /// <summary>
    /// ПАТТЕРН: COMPOSITE — собрать пакет услуг из комнаты и сервисов.
    /// RoomPackageComponent содержит SingleRoomComponent + ServiceComponent'ы.
    /// Демонстрирует древовидную структуру с рекурсивным расчётом цены.
    /// </summary>
    [HttpPost("package")]
    [ProducesResponseType(typeof(PackagePreviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PreviewPackage(
        [FromBody] CreatePackageRequestDto request, CancellationToken ct)
    {
        try
        {
            var room = await _rooms.GetByIdAsync(request.RoomId, ct)
                ?? throw new InvalidOperationException($"Room {request.RoomId} not found.");

            // Composite: строим дерево компонентов
            var package = new RoomPackageComponent(request.PackageName);

            // Лист — одиночный номер
            package.Add(new SingleRoomComponent(room));

            // Листья — дополнительные услуги
            foreach (var svc in request.Services)
            {
                package.Add(new ServiceComponent(
                    svc.Name,
                    new Money(svc.PricePerNight, room.BasePrice.Currency)));
            }

            // Рекурсивный расчёт суммарной цены и описания
            return Ok(new PackagePreviewDto
            {
                PackageName = request.PackageName,
                TotalPricePerNight = package.GetPrice().Amount,
                Currency = package.GetPrice().Currency,
                Description = package.GetDescription(),
                ComponentCount = package.Components.Count
            });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

// ── DTOs ──────────────────────────────────────────────────────

public class CreateRoomRequestDto
{
    public Guid HotelId { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    /// <summary>"luxury" или "budget" — определяет абстрактную фабрику.</summary>
    public string? Category { get; set; }
}

public class RoomCreatedDto
{
    public Guid RoomId { get; set; }
    public string RoomNumber { get; set; } = "";
    public string Category { get; set; } = "";
    public int Floor { get; set; }
    public decimal BasePrice { get; set; }
    public string Currency { get; set; } = "";
    public string PricingPolicy { get; set; } = "";
    public string CancellationPolicy { get; set; } = "";
    public List<string> Amenities { get; set; } = new();
    public string Description { get; set; } = "";
}

public class CreatePackageRequestDto
{
    public Guid RoomId { get; set; }
    public string PackageName { get; set; } = "";
    public List<ServiceDto> Services { get; set; } = new();
}

public class ServiceDto
{
    public string Name { get; set; } = "";
    public decimal PricePerNight { get; set; }
}

public class PackagePreviewDto
{
    public string PackageName { get; set; } = "";
    public decimal TotalPricePerNight { get; set; }
    public string Currency { get; set; } = "";
    public string Description { get; set; } = "";
    public int ComponentCount { get; set; }
}
