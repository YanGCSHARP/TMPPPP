using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Decorators;

/// <summary>
/// Базовый класс для всех ценовых декораторов.
/// Делегирует расчёт внутреннему IRoomPricingService.
/// </summary>
public abstract class PricingDecoratorBase : IRoomPricingService
{
    protected readonly IRoomPricingService Inner;

    protected PricingDecoratorBase(IRoomPricingService inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public abstract Money CalculatePrice(Booking booking);
}
