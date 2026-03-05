using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Composite;

/// <summary>
/// Дополнительная услуга как лист Composite (Breakfast, SPA, Transfer и т.д.).
/// </summary>
public class ServiceComponent : IRoomComponent
{
    public string Name { get; }
    public Money Price { get; }

    public ServiceComponent(string name, Money price)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }

    public Money GetPrice() => Price;
    public string GetDescription() => Name;
}
