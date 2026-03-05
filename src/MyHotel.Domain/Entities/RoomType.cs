using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Entities;

/// <summary>
/// Тип номера — шаблон с базовой ценой и вместимостью.
/// </summary>
public class RoomType : EntityBase
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public Money BasePrice { get; private set; } = null!;
    public int MaxOccupancy { get; private set; }
    public RoomCategory Category { get; private set; }

    private RoomType() : base() { }

    public RoomType(string name, Money basePrice, int maxOccupancy,
                    RoomCategory category, string description = "")
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        BasePrice = basePrice ?? throw new ArgumentNullException(nameof(basePrice));
        MaxOccupancy = maxOccupancy > 0
            ? maxOccupancy
            : throw new ArgumentOutOfRangeException(nameof(maxOccupancy),
                "Max occupancy must be positive.");
        Category = category;
        Description = description;
    }

    public void UpdateBasePrice(Money newPrice)
    {
        BasePrice = newPrice ?? throw new ArgumentNullException(nameof(newPrice));
    }
}
