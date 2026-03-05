using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Decorators;

/// <summary>
/// Decorator: скидка за лояльность.
/// Пороги: 1000+ баллов → 5 %, 5000+ → 10 %, 10 000+ → 15 %.
/// </summary>
public class LoyaltyDiscountDecorator : PricingDecoratorBase
{
    public LoyaltyDiscountDecorator(IRoomPricingService inner) : base(inner) { }

    public override Money CalculatePrice(Booking booking)
    {
        var basePrice = Inner.CalculatePrice(booking);
        var discountPercent = GetLoyaltyDiscount(booking.Customer);

        return discountPercent == 0m
            ? basePrice
            : basePrice.Multiply(1m - discountPercent / 100m);
    }

    private static decimal GetLoyaltyDiscount(Customer? customer)
    {
        if (customer is null) return 0m;

        return customer.LoyaltyPoints switch
        {
            >= 10_000 => 15m,
            >= 5_000  => 10m,
            >= 1_000  => 5m,
            _         => 0m
        };
    }
}
