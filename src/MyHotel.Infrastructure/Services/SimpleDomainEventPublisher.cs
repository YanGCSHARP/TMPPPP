using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;

namespace MyHotel.Infrastructure.Services;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: OBSERVER (Поведенческий #13) — диспетчер (Subject)
/// ══════════════════════════════════════════════════════════════
///
///  Управляет подписками и рассылает доменные события
///  зарегистрированным обработчикам (IDomainEventHandler&lt;T&gt;).
///
///  Subscribe&lt;T&gt;(handler) — подписка
///  PublishAsync(event)    — вызов всех подписчиков для типа события
/// </summary>
public class DomainEventDispatcher : IDomainEventPublisher
{
    // Тип события → список обработчиков (хранятся как object, приводятся при вызове)
    private readonly Dictionary<Type, List<object>> _handlers = new();
    private readonly List<IDomainEvent> _publishedEvents = new();

    /// <summary>Все опубликованные события (для тестов / аудита).</summary>
    public IReadOnlyList<IDomainEvent> PublishedEvents => _publishedEvents.AsReadOnly();

    /// <summary>Зарегистрировать обработчик для события типа TEvent.</summary>
    public void Subscribe<TEvent>(IDomainEventHandler<TEvent> handler)
        where TEvent : IDomainEvent
    {
        ArgumentNullException.ThrowIfNull(handler);
        var eventType = typeof(TEvent);

        if (!_handlers.ContainsKey(eventType))
            _handlers[eventType] = new List<object>();

        _handlers[eventType].Add(handler);
    }

    /// <summary>Удалить подписку.</summary>
    public void Unsubscribe<TEvent>(IDomainEventHandler<TEvent> handler)
        where TEvent : IDomainEvent
    {
        var eventType = typeof(TEvent);
        if (_handlers.TryGetValue(eventType, out var list))
            list.Remove(handler);
    }

    /// <summary>Опубликовать событие — вызвать все подписанные обработчики.</summary>
    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _publishedEvents.Add(domainEvent);

        var eventType = domainEvent.GetType();
        if (!_handlers.TryGetValue(eventType, out var handlers))
            return;

        // Вызываем через рефлексию метод HandleAsync на каждом обработчике
        var handlerInterfaceType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        var handleMethod = handlerInterfaceType.GetMethod("HandleAsync")!;

        foreach (var handler in handlers)
        {
            var task = (Task)handleMethod.Invoke(handler, new object[] { domainEvent, ct })!;
            await task;
        }
    }

    /// <summary>Количество зарегистрированных типов событий.</summary>
    public int RegisteredEventTypes => _handlers.Count;
}
