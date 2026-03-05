using MyHotel.Application.Interfaces;

namespace MyHotel.Application.Decorators;

/// <summary>
/// Конфигуратор цепочки декораторов ценообразования.
/// Пример композиции:
///   base → +seasonal → −loyalty → +tax
/// </summary>
public static class PricingPipelineFactory
{
    /// <summary>
    /// Создаёт стандартную цепочку декораторов:
    /// BasePricingService → SeasonalPricingDecorator → LoyaltyDiscountDecorator → TaxPricingDecorator.
    /// </summary>
    public static IRoomPricingService CreateDefault()
    {
        IRoomPricingService pipeline = new BasePricingService();
        pipeline = new SeasonalPricingDecorator(pipeline);
        pipeline = new LoyaltyDiscountDecorator(pipeline);
        pipeline = new TaxPricingDecorator(pipeline);
        return pipeline;
    }

    /// <summary>Только базовая цена + налог (без скидок и сезонных надбавок).</summary>
    public static IRoomPricingService CreateBaseWithTax()
    {
        IRoomPricingService pipeline = new BasePricingService();
        pipeline = new TaxPricingDecorator(pipeline);
        return pipeline;
    }
}
