using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Стратегия ценообразования, создаваемая Abstract Factory вместе с Room.
/// </summary>
public interface IPricingPolicy
{
    string PolicyName { get; }

    /// <summary>Рассчитывает итоговую стоимость по базовой цене и датам.</summary>
    Money CalculatePrice(Money basePrice, DateRange dates);
}
