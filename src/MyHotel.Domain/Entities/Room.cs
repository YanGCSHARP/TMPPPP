using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Entities;

/// <summary>
/// Конкретный физический номер в отеле.
/// Создаётся как через конструктор, так и через Abstract Factory.
/// </summary>
public class Room : EntityBase
{
    public Guid HotelId { get; private set; }
    public string RoomNumber { get; private set; } = null!;
    public int Floor { get; private set; }
    public RoomCategory Category { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public Money BasePrice { get; private set; } = null!;
    public int MaxOccupancy { get; private set; }
    public bool IsAvailable { get; private set; }

    private readonly List<string> _amenities = new();
    public IReadOnlyList<string> Amenities => _amenities.AsReadOnly();

    private Room() : base() { }

    public Room(Guid hotelId, string roomNumber, int floor,
                RoomCategory category, Money basePrice,
                int maxOccupancy, string description = "")
    {
        HotelId = hotelId;
        RoomNumber = roomNumber ?? throw new ArgumentNullException(nameof(roomNumber));
        Floor = floor;
        Category = category;
        BasePrice = basePrice ?? throw new ArgumentNullException(nameof(basePrice));
        MaxOccupancy = maxOccupancy > 0
            ? maxOccupancy
            : throw new ArgumentOutOfRangeException(nameof(maxOccupancy),
                "Max occupancy must be positive.");
        Description = description;
        IsAvailable = true;
    }

    public void AddAmenity(string amenity)
    {
        if (!string.IsNullOrWhiteSpace(amenity))
            _amenities.Add(amenity);
    }

    public void AddAmenities(IEnumerable<string> amenities)
    {
        foreach (var a in amenities)
            AddAmenity(a);
    }

    public void SetAvailability(bool isAvailable) => IsAvailable = isAvailable;

    public void UpdateBasePrice(Money newPrice)
    {
        BasePrice = newPrice ?? throw new ArgumentNullException(nameof(newPrice));
    }

    public void UpdateDescription(string description) =>
        Description = description ?? string.Empty;
}
