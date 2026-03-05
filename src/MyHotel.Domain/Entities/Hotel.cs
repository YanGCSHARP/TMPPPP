using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Entities;

public class Hotel : EntityBase
{
    public string Name { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public int StarRating { get; private set; }
    public string Description { get; private set; } = string.Empty;

    private readonly List<Room> _rooms = new();
    public IReadOnlyList<Room> Rooms => _rooms.AsReadOnly();

    private Hotel() : base() { }

    public Hotel(string name, string address, string city, string country,
                 int starRating, string description = "")
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        City = city ?? throw new ArgumentNullException(nameof(city));
        Country = country ?? throw new ArgumentNullException(nameof(country));
        StarRating = starRating is >= 1 and <= 5
            ? starRating
            : throw new ArgumentOutOfRangeException(nameof(starRating),
                "Star rating must be between 1 and 5.");
        Description = description;
    }

    public void AddRoom(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        _rooms.Add(room);
    }

    public void RemoveRoom(Room room) => _rooms.Remove(room);

    public IEnumerable<Room> GetAvailableRooms() =>
        _rooms.Where(r => r.IsAvailable);

    public IEnumerable<Room> GetRoomsByCategory(RoomCategory category) =>
        _rooms.Where(r => r.Category == category);
}
