using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Decorators;

/// <summary>
/// Decorator: сезонная наценка.
/// Лето (июнь–август) +30 %, зима (декабрь–февраль) +10 %, новогодний пик +50 %.
/// </summary>
public class SeasonalPricingDecorator : PricingDecoratorBase
{
    public SeasonalPricingDecorator(IRoomPricingService inner) : base(inner) { }

    public override Money CalculatePrice(Booking booking)
    {
        var basePrice = Inner.CalculatePrice(booking);
        var surchargePercent = GetSeasonalSurcharge(booking.Dates.CheckIn);

        return surchargePercent == 0m
            ? basePrice
            : basePrice.Multiply(1m + surchargePercent / 100m);
    }

    private static decimal GetSeasonalSurcharge(DateTime checkIn)
    {
        var month = checkIn.Month;

        // Новогодний пик (25 декабря – 5 января)
        if ((month == 12 && checkIn.Day >= 25) || (month == 1 && checkIn.Day <= 5))
            return 50m;

        // Лето
        if (month is >= 6 and <= 8)
            return 30m;

        // Зимний период
        if (month is 12 or 1 or 2)
            return 10m;

        return 0m;
    }
}
