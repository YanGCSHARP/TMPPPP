using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Composite;

/// <summary>
/// Лист Composite — обёртка над физическим Room.
/// </summary>
public class SingleRoomComponent : IRoomComponent
{
    private readonly Room _room;

    public SingleRoomComponent(Room room)
    {
        _room = room ?? throw new ArgumentNullException(nameof(room));
    }

    public Room Room => _room;

    public Money GetPrice() => _room.BasePrice;

    public string GetDescription() =>
        $"Room {_room.RoomNumber} ({_room.Category}) — {_room.Description}";
}
