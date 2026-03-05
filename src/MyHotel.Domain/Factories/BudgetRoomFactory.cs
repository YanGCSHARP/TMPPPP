using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Policies;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Factories;

/// <summary>
/// Concrete Abstract Factory: порождает budget-семейство (Room, PricingPolicy, CancellationPolicy).
/// Номер получает категорию Budget, базовые удобства и низкую стоимость.
/// </summary>
public class BudgetRoomFactory : IRoomFactory
{
    private static readonly Money DefaultBudgetBasePrice = new(80m, "USD");
    private const int DefaultMaxOccupancy = 2;

    public Room CreateRoom(Guid hotelId, string roomNumber, int floor)
    {
        var room = new Room(
            hotelId, roomNumber, floor,
            RoomCategory.Budget,
            DefaultBudgetBasePrice,
            DefaultMaxOccupancy,
            "Comfortable budget room");

        room.AddAmenities(new[]
        {
            "Double bed",
            "TV",
            "Wi-Fi",
            "Air conditioning"
        });

        return room;
    }

    public IPricingPolicy CreatePricingPolicy() => new BudgetPricingPolicy();

    public ICancellationPolicy CreateCancellationPolicy() => new BudgetCancellationPolicy();

    public RoomPackage CreateRoomPackage(Guid hotelId, string roomNumber, int floor) =>
        new(CreateRoom(hotelId, roomNumber, floor),
            CreatePricingPolicy(),
            CreateCancellationPolicy());
}
