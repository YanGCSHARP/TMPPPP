namespace MyHotel.Domain.Events;

/// <summary>
/// Маркерный интерфейс доменного события (используется паттерном Observer на следующих этапах).
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
