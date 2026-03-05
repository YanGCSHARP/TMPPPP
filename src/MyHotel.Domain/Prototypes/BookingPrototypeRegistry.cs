using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Prototypes;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: PROTOTYPE (Порождающий #5)
/// ══════════════════════════════════════════════════════════════
///
///  Реестр именованных шаблонов бронирований (прототипов).
///  Позволяет:
///    — зарегистрировать типовую бронь («Weekend Getaway», «Business Trip»)
///    — создать новое бронирование клонированием шаблона
///      с подстановкой нового гостя и/или дат.
///
///  Booking реализует IPrototype&lt;Booking&gt; с методами
///  Clone(), CloneWithNewDates(), CloneForCustomer().
/// ══════════════════════════════════════════════════════════════
/// </summary>
public class BookingPrototypeRegistry
{
    private readonly Dictionary<string, Booking> _prototypes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Регистрирует именованный шаблон бронирования.</summary>
    public void Register(string name, Booking prototype)
    {
        ArgumentNullException.ThrowIfNull(prototype);
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Prototype name is required.", nameof(name));

        _prototypes[name] = prototype;
    }

    /// <summary>Удалить шаблон.</summary>
    public bool Unregister(string name) => _prototypes.Remove(name);

    /// <summary>Получить список зарегистрированных шаблонов.</summary>
    public IReadOnlyCollection<string> GetRegisteredNames() =>
        _prototypes.Keys.ToList().AsReadOnly();

    /// <summary>
    /// Клонировать шаблон, подставив нового гостя и даты.
    /// Возвращает полностью независимую копию в статусе New.
    /// </summary>
    public Booking CreateFromPrototype(string name, Customer customer, DateRange dates)
    {
        if (!_prototypes.TryGetValue(name, out var prototype))
            throw new KeyNotFoundException($"Booking prototype '{name}' is not registered.");

        return prototype.CloneForCustomer(customer, dates);
    }

    /// <summary>Клонировать шаблон с теми же датами, но для нового гостя.</summary>
    public Booking CreateFromPrototype(string name, Customer customer)
    {
        if (!_prototypes.TryGetValue(name, out var prototype))
            throw new KeyNotFoundException($"Booking prototype '{name}' is not registered.");

        return prototype.CloneForCustomer(customer, prototype.Dates);
    }

    /// <summary>Клонировать шаблон с новыми датами (тот же гость-шаблон).</summary>
    public Booking RepeatBooking(string name, DateRange newDates)
    {
        if (!_prototypes.TryGetValue(name, out var prototype))
            throw new KeyNotFoundException($"Booking prototype '{name}' is not registered.");

        return prototype.CloneWithNewDates(newDates);
    }
}
