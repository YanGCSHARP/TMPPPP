using MyHotel.Domain.Events;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: OBSERVER (Поведенческий #13) — подписчик
/// ══════════════════════════════════════════════════════════════
///
///  Обобщённый обработчик доменных событий.
///  Конкретные реализации:
///    • EmailNotificationHandler
///    • SmsNotificationHandler
///    • AnalyticsHandler
///    • InventoryUpdateHandler
/// </summary>
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent @event, CancellationToken ct = default);
}
