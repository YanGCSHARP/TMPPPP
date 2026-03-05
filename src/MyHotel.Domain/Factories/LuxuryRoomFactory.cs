using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Policies;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Factories;

/// <summary>
/// Concrete Abstract Factory: порождает luxury-семейство (Room, PricingPolicy, CancellationPolicy).
/// Номер получает категорию Luxury, премиальные удобства и высокую базовую цену.
/// </summary>
public class LuxuryRoomFactory : IRoomFactory
{
    private static readonly Money DefaultLuxuryBasePrice = new(350m, "USD");
    private const int DefaultMaxOccupancy = 3;

    public Room CreateRoom(Guid hotelId, string roomNumber, int floor)
    {
        var room = new Room(
            hotelId, roomNumber, floor,
            RoomCategory.Luxury,
            DefaultLuxuryBasePrice,
            DefaultMaxOccupancy,
            "Luxury suite with panoramic view");

        room.AddAmenities(new[]
        {
            "King-size bed",
            "Mini-bar",
            "Jacuzzi",
            "Nespresso machine",
            "Bathrobe & slippers",
            "Smart TV 65\"",
            "Room service 24/7",
            "Welcome champagne"
        });

        return room;
    }

    public IPricingPolicy CreatePricingPolicy() => new LuxuryPricingPolicy();

    public ICancellationPolicy CreateCancellationPolicy() => new LuxuryCancellationPolicy();

    public RoomPackage CreateRoomPackage(Guid hotelId, string roomNumber, int floor) =>
        new(CreateRoom(hotelId, roomNumber, floor),
            CreatePricingPolicy(),
            CreateCancellationPolicy());
}
