using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Composite;

/// <summary>
/// Композит — пакет, который содержит коллекцию IRoomComponent
/// (номера + доп. услуги). Суммирует цену и описание рекурсивно.
/// Пример: «Романтический уикенд» = Room + Breakfast + SPA + Transfer.
/// </summary>
public class RoomPackageComponent : IRoomComponent
{
    private readonly string _packageName;
    private readonly List<IRoomComponent> _components = new();

    public IReadOnlyList<IRoomComponent> Components => _components.AsReadOnly();

    public RoomPackageComponent(string packageName)
    {
        _packageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    }

    public void Add(IRoomComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);
        _components.Add(component);
    }

    public void Remove(IRoomComponent component) =>
        _components.Remove(component);

    public Money GetPrice()
    {
        if (_components.Count == 0)
            return Money.Zero();

        var total = _components[0].GetPrice();
        for (var i = 1; i < _components.Count; i++)
            total = total.Add(_components[i].GetPrice());
        return total;
    }

    public string GetDescription()
    {
        var parts = _components.Select(c => c.GetDescription());
        return $"[Package: {_packageName}] {{ {string.Join(" + ", parts)} }}";
    }
}
