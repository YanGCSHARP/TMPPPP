namespace MyHotel.Domain.Prototypes;

/// <summary>
/// Паттерн Prototype — обобщённый интерфейс глубокого клонирования.
/// </summary>
public interface IPrototype<out T>
{
    /// <summary>Создаёт глубокую копию объекта с новым идентификатором.</summary>
    T Clone();
}
