using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Strategies;

/// <summary>
/// Weekend-стратегия: +25 % за пятницу/субботу, стандартная цена — в будни.
/// Считает по-дневно.
/// </summary>
public class WeekendPricingStrategy : IPricingStrategy
{
    private const decimal WeekendSurcharge = 1.25m;

    public string StrategyName => "Weekend";

    public Money CalculatePrice(Booking booking, Money basePrice)
    {
        var total = Money.Zero(basePrice.Currency);

        for (var day = booking.Dates.CheckIn; day < booking.Dates.CheckOut; day = day.AddDays(1))
        {
            var rate = day.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday
                ? basePrice.Multiply(WeekendSurcharge)
                : basePrice;
            total = total.Add(rate);
        }

        return total;
    }
}
