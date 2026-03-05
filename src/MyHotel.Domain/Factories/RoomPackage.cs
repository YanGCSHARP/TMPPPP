using MyHotel.Domain.Entities;
using MyHotel.Domain.Policies;

namespace MyHotel.Domain.Factories;

/// <summary>
/// Результат работы Abstract Factory: согласованный «пакет» для одного номера.
/// </summary>
public sealed class RoomPackage
{
    public Room Room { get; }
    public IPricingPolicy PricingPolicy { get; }
    public ICancellationPolicy CancellationPolicy { get; }

    public RoomPackage(Room room, IPricingPolicy pricingPolicy,
                       ICancellationPolicy cancellationPolicy)
    {
        Room = room ?? throw new ArgumentNullException(nameof(room));
        PricingPolicy = pricingPolicy ?? throw new ArgumentNullException(nameof(pricingPolicy));
        CancellationPolicy = cancellationPolicy ?? throw new ArgumentNullException(nameof(cancellationPolicy));
    }
}
