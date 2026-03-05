using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Singleton;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Decorators;

/// <summary>
/// Decorator: добавление НДС/налога.
/// Ставка берётся из HotelConfigurationManager (Singleton).
/// </summary>
public class TaxPricingDecorator : PricingDecoratorBase
{
    public TaxPricingDecorator(IRoomPricingService inner) : base(inner) { }

    public override Money CalculatePrice(Booking booking)
    {
        var basePrice = Inner.CalculatePrice(booking);
        var taxRate = HotelConfigurationManager.Instance.TaxRate;
        return basePrice.Multiply(1m + taxRate);
    }
}
