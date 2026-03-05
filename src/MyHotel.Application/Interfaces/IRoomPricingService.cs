using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: DECORATOR (Структурный #8) — интерфейс компонента
/// ══════════════════════════════════════════════════════════════
///
///  Рассчитывает итоговую стоимость бронирования.
///  Реализации:
///    • BasePricingService          — базовый расчёт
///    • SeasonalPricingDecorator    — сезонная наценка
///    • LoyaltyDiscountDecorator    — скидка за лояльность
///    • TaxPricingDecorator         — добавление НДС
/// </summary>
public interface IRoomPricingService
{
    Money CalculatePrice(Booking booking);
}
