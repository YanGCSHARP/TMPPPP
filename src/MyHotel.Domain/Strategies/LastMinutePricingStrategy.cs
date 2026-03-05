using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Strategies;

/// <summary>
/// Last-minute стратегия: скидка растёт, чем ближе дата заезда.
/// ≤3 дня → −30 %, ≤7 дней → −20 %, ≤14 дней → −10 %, иначе обычная цена.
/// </summary>
public class LastMinutePricingStrategy : IPricingStrategy
{
    public string StrategyName => "LastMinute";

    public Money CalculatePrice(Booking booking, Money basePrice)
    {
        var total = basePrice.Multiply(booking.Dates.Nights);
        var daysUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalDays;

        var discount = daysUntilCheckIn switch
        {
            <= 3  => 0.30m,
            <= 7  => 0.20m,
            <= 14 => 0.10m,
            _     => 0m
        };

        return discount > 0
            ? total.Multiply(1m - discount)
            : total;
    }
}
