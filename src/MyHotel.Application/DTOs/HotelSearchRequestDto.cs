namespace MyHotel.Application.DTOs;

/// <summary>Запрос на поиск отелей.</summary>
public class HotelSearchRequestDto
{
    public string? City { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int? MinStars { get; set; }
    public int? MaxStars { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? Guests { get; set; }
}
