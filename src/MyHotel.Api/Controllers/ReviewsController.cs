using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotel.Application.DTOs;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;

namespace MyHotel.Api.Controllers;

/// <summary>
/// Отзывы по отелям.
/// GET — публичный. POST — требует авторизации (роль Client или Admin).
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewRepository _reviews;
    private readonly IHotelRepository _hotels;

    public ReviewsController(IReviewRepository reviews, IHotelRepository hotels)
    {
        _reviews = reviews;
        _hotels = hotels;
    }

    /// <summary>GET /api/hotels/{hotelId}/reviews — список отзывов.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviews(Guid hotelId, CancellationToken ct)
    {
        var reviews = await _reviews.GetByHotelIdAsync(hotelId, ct);
        var dtos = reviews.Select(r => new ReviewDto
        {
            ReviewId = r.Id,
            HotelId = r.HotelId,
            CustomerId = r.CustomerId,
            CustomerName = r.Customer?.FullName ?? "Anonymous",
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAt = r.CreatedAt
        });
        return Ok(dtos);
    }

    /// <summary>POST /api/hotels/{hotelId}/reviews — создать отзыв (авторизация).</summary>
    [HttpPost]
    [Authorize(Roles = "Client,Admin")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateReview(
        Guid hotelId,
        [FromBody] CreateReviewRequestDto request,
        CancellationToken ct)
    {
        try
        {
            // Проверяем отель
            var hotel = await _hotels.GetByIdAsync(hotelId, ct);
            if (hotel is null)
                return NotFound(new { error = $"Hotel {hotelId} not found." });

            // Берём customerId из JWT-клейма
            var customerIdClaim = User.FindFirstValue("customerId");
            if (string.IsNullOrEmpty(customerIdClaim) || !Guid.TryParse(customerIdClaim, out var customerId))
                return BadRequest(new { error = "Customer profile not found. Please re-register." });

            var review = new Review(hotelId, customerId, request.Rating, request.Comment);
            await _reviews.AddAsync(review, ct);

            var dto = new ReviewDto
            {
                ReviewId = review.Id,
                HotelId = review.HotelId,
                CustomerId = review.CustomerId,
                CustomerName = "",
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return Created($"/api/hotels/{hotelId}/reviews", dto);
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
