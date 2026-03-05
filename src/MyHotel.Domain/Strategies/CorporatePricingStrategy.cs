using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Strategies;

/// <summary>
/// Корпоративная скидка — фиксированный процент от базовой цены × ночи.
/// </summary>
public class CorporatePricingStrategy : IPricingStrategy
{
    private readonly decimal _discountPercent;

    public string StrategyName => "Corporate";

    public CorporatePricingStrategy(decimal discountPercent = 15m)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent));
        _discountPercent = discountPercent;
    }

    public Money CalculatePrice(Booking booking, Money basePrice)
    {
        var total = basePrice.Multiply(booking.Dates.Nights);
        return total.Multiply(1m - _discountPercent / 100m);
    }
}
