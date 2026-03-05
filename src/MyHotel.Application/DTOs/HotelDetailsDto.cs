namespace MyHotel.Application.DTOs;

/// <summary>Детальная информация об отеле (включая комнаты).</summary>
public class HotelDetailsDto
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;
    public int StarRating { get; set; }
    public string Description { get; set; } = string.Empty;
    public double AverageReviewRating { get; set; }
    public int ReviewCount { get; set; }
    public List<RoomDto> Rooms { get; set; } = new();
}

/// <summary>Информация о номере.</summary>
public class RoomDto
{
    public Guid RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int Floor { get; set; }
    public string Category { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public string Currency { get; set; } = "USD";
    public int MaxOccupancy { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> Amenities { get; set; } = new();
}
