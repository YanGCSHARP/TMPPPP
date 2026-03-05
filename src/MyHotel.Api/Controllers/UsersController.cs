using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Repositories;

namespace MyHotel.Api.Controllers;

/// <summary>
/// Профиль текущего пользователя.
/// Все эндпоинты требуют авторизации.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly ICustomerRepository _customers;
    private readonly IAuthService _auth;

    public UsersController(
        IUserRepository users,
        ICustomerRepository customers,
        IAuthService auth)
    {
        _users = users;
        _customers = customers;
        _auth = auth;
    }

    /// <summary>GET /api/users/me — профиль текущего пользователя.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var user = await _users.GetByIdAsync(userId.Value, ct);
        if (user is null) return NotFound();

        // Ищем связанного Customer
        var customers = await _customers.GetAllAsync(ct);
        var customer = customers.FirstOrDefault(c => c.UserId == userId);

        return Ok(new UserProfileDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role.ToString(),
            CustomerId = customer?.Id,
            FirstName = customer?.FirstName,
            LastName = customer?.LastName,
            Phone = customer?.Phone,
            LoyaltyPoints = customer?.LoyaltyPoints ?? 0,
            CreatedAt = user.CreatedAt
        });
    }

    /// <summary>PUT /api/users/me/password — смена пароля.</summary>
    [HttpPut("me/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequestDto request, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await _auth.ChangePasswordAsync(userId.Value,
                request.CurrentPassword, request.NewPassword, ct);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>PUT /api/users/me/profile — обновление профиля (имя, телефон).</summary>
    [HttpPut("me/profile")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequestDto request, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var customers = await _customers.GetAllAsync(ct);
        var customer = customers.FirstOrDefault(c => c.UserId == userId);
        if (customer is null)
            return BadRequest(new { error = "Customer profile not found." });

        customer.UpdateProfile(request.FirstName, request.LastName, request.Phone ?? "");
        await _customers.UpdateAsync(customer, ct);

        return NoContent();
    }

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
