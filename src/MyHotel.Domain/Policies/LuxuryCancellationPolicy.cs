using MyHotel.Domain.Entities;
using MyHotel.Domain.Singleton;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Luxury: гибкая отмена. Бесплатная отмена за 48+ часов, 50 % штраф за 24-48 ч.
/// </summary>
public class LuxuryCancellationPolicy : ICancellationPolicy
{
    public string PolicyDescription =>
        "Free cancellation 48 h before check-in. 50 % penalty within 24-48 h. " +
        "No cancellation within 24 h.";

    public bool CanCancelFree(Booking booking)
    {
        var hoursUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalHours;
        return hoursUntilCheckIn >= 48;
    }

    public Money CalculatePenalty(Booking booking)
    {
        var currency = HotelConfigurationManager.Instance.DefaultCurrency;
        var hoursUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalHours;

        if (hoursUntilCheckIn >= 48)
            return Money.Zero(currency);

        if (hoursUntilCheckIn >= 24)
            return booking.TotalPrice.Multiply(0.5m);

        // Менее 24 часов — полный штраф
        return booking.TotalPrice;
    }
}
