using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Strategies;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: STRATEGY (Поведенческий #11)
/// ══════════════════════════════════════════════════════════════
///
///  Определяет семейство алгоритмов ценообразования.
///  Каждая стратегия модифицирует базовую цену в зависимости
///  от бизнес-правил (выходные, корпоративный тариф, last-minute и т.д.).
/// </summary>
public interface IPricingStrategy
{
    string StrategyName { get; }

    /// <summary>
    /// Рассчитывает цену на основании данных бронирования и базовой стоимости.
    /// </summary>
    Money CalculatePrice(Booking booking, Money basePrice);
}
