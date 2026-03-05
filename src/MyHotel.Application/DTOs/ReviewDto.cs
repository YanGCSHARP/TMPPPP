namespace MyHotel.Application.DTOs;

/// <summary>Отзыв для отображения.</summary>
public class ReviewDto
{
    public Guid ReviewId { get; set; }
    public Guid HotelId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = null!;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
