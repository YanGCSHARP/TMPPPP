using MyHotel.Domain.Events;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// Публикатор доменных событий (Observer будет реализован позже, 
/// пока — точка расширения).
/// </summary>
public interface IDomainEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default);
}
