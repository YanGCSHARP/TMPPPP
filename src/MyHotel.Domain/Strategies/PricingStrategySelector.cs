using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;

namespace MyHotel.Domain.Strategies;

/// <summary>
/// Селектор стратегии — выбирает IPricingStrategy по данным бронирования.
/// Логика:
///   1. Corporate booking → CorporatePricingStrategy
///   2. Check-in ≤14 дней и Standard → LastMinutePricingStrategy
///   3. Даты содержат выходные → WeekendPricingStrategy
///   4. По умолчанию → StandardPricingStrategy
/// </summary>
public class PricingStrategySelector
{
    public IPricingStrategy Select(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);

        // 1. Корпоративная бронь
        if (booking.Type == BookingType.Corporate)
            return new CorporatePricingStrategy();

        // 2. Last-minute (≤14 дней до заезда)
        var daysUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalDays;
        if (daysUntilCheckIn <= 14 && booking.Type == BookingType.Standard)
            return new LastMinutePricingStrategy();

        // 3. Выходные
        if (booking.Dates.ContainsWeekend())
            return new WeekendPricingStrategy();

        // 4. Стандартная стратегия
        return new StandardPricingStrategy();
    }
}
