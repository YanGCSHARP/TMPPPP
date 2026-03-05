namespace MyHotel.Application.DTOs;

/// <summary>Краткая информация об отеле в результатах поиска.</summary>
public class HotelSearchResultDto
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;
    public int StarRating { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal MinPricePerNight { get; set; }
    public string Currency { get; set; } = "USD";
    public int AvailableRoomsCount { get; set; }
    public double AverageReviewRating { get; set; }
    public int ReviewCount { get; set; }
}
