namespace MyHotel.Domain.Enums;

/// <summary>
/// Категория номера — используется Abstract Factory для порождения
/// согласованных семейств (Room + PricingPolicy + CancellationPolicy).
/// </summary>
public enum RoomCategory
{
    Budget = 0,
    Standard = 1,
    Luxury = 2
}
