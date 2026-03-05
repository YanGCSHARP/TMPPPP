using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Ценообразование для luxury-номеров: наценка ×1.5 + доплата за выходные.
/// Создаётся через <see cref="MyHotel.Domain.Factories.LuxuryRoomFactory"/>.
/// </summary>
public class LuxuryPricingPolicy : IPricingPolicy
{
    private const decimal LuxuryMultiplier = 1.5m;
    private const decimal WeekendSurchargePercent = 20m;

    public string PolicyName => "Luxury Pricing";

    public Money CalculatePrice(Money basePrice, DateRange dates)
    {
        var nightlyRate = basePrice.Multiply(LuxuryMultiplier);
        var total = Money.Zero(basePrice.Currency);

        for (var day = dates.CheckIn; day < dates.CheckOut; day = day.AddDays(1))
        {
            var rate = nightlyRate;
            if (day.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday)
                rate = rate.Multiply(1m + WeekendSurchargePercent / 100m);
            total = total.Add(rate);
        }

        return total;
    }
}
