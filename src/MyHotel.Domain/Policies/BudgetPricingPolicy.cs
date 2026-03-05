using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Ценообразование для budget-номеров: скидка ×0.85 без выходных наценок.
/// Создаётся через <see cref="MyHotel.Domain.Factories.BudgetRoomFactory"/>.
/// </summary>
public class BudgetPricingPolicy : IPricingPolicy
{
    private const decimal BudgetMultiplier = 0.85m;

    public string PolicyName => "Budget Pricing";

    public Money CalculatePrice(Money basePrice, DateRange dates)
    {
        var nightlyRate = basePrice.Multiply(BudgetMultiplier);
        return nightlyRate.Multiply(dates.Nights);
    }
}
