using MyHotel.Domain.Entities;
using MyHotel.Domain.Singleton;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Budget: строгая отмена. Бесплатная только за 72+ часов, иначе 100 % штраф.
/// </summary>
public class BudgetCancellationPolicy : ICancellationPolicy
{
    public string PolicyDescription =>
        "Free cancellation 72 h before check-in. Full penalty otherwise.";

    public bool CanCancelFree(Booking booking)
    {
        var hoursUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalHours;
        return hoursUntilCheckIn >= 72;
    }

    public Money CalculatePenalty(Booking booking)
    {
        var currency = HotelConfigurationManager.Instance.DefaultCurrency;
        var hoursUntilCheckIn = (booking.Dates.CheckIn - DateTime.UtcNow).TotalHours;

        return hoursUntilCheckIn >= 72
            ? Money.Zero(currency)
            : booking.TotalPrice;
    }
}
