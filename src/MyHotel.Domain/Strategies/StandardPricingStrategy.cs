using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Strategies;

/// <summary>Стандартная стратегия — без модификаций, цена × ночи.</summary>
public class StandardPricingStrategy : IPricingStrategy
{
    public string StrategyName => "Standard";

    public Money CalculatePrice(Booking booking, Money basePrice)
    {
        return basePrice.Multiply(booking.Dates.Nights);
    }
}
