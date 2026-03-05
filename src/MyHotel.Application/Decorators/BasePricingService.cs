using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Strategies;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Decorators;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: DECORATOR (Структурный #8) + STRATEGY (Поведенческий #11)
/// ══════════════════════════════════════════════════════════════
///
///  Базовый элемент цепочки декораторов.
///  Делегирует расчёт выбранной IPricingStrategy (через PricingStrategySelector).
///  Если стратегия не задана — использует StandardPricingStrategy.
/// </summary>
public class BasePricingService : IRoomPricingService
{
    private readonly PricingStrategySelector _strategySelector;

    public BasePricingService() : this(new PricingStrategySelector()) { }

    public BasePricingService(PricingStrategySelector strategySelector)
    {
        _strategySelector = strategySelector
            ?? throw new ArgumentNullException(nameof(strategySelector));
    }

    public Money CalculatePrice(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);

        // Определяем базовую «за ночь» цену из Composite или Room
        var nightlyRate = booking.RoomComponent is not null
            ? booking.RoomComponent.GetPrice()
            : booking.Room?.BasePrice
              ?? throw new InvalidOperationException("Room or RoomComponent must be set.");

        // Strategy: выбираем алгоритм ценообразования по данным брони
        var strategy = _strategySelector.Select(booking);
        return strategy.CalculatePrice(booking, nightlyRate);
    }
}
