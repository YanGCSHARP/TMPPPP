using MyHotel.Application.Interfaces;
using MyHotel.Domain.ValueObjects;
using System.Collections.Concurrent;

namespace MyHotel.Infrastructure.Proxies;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: PROXY (Структурный #10)
/// ══════════════════════════════════════════════════════════════
///
///  Кэширующий прокси перед реальным RoomAvailabilityService.
///    • Перед обращением к реальному сервису (тяжёлый запрос к БД)
///      проверяет in-memory кэш.
///    • Результат кэшируется на заданный TTL.
///    • Добавляет логирование вызовов.
///
///  Реализует тот же интерфейс IRoomAvailabilityService.
/// </summary>
public class CachedRoomAvailabilityProxy : IRoomAvailabilityService
{
    private readonly IRoomAvailabilityService _realService;
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();
    private readonly TimeSpan _cacheTtl;

    public CachedRoomAvailabilityProxy(
        IRoomAvailabilityService realService,
        TimeSpan? cacheTtl = null)
    {
        _realService = realService ?? throw new ArgumentNullException(nameof(realService));
        _cacheTtl = cacheTtl ?? TimeSpan.FromSeconds(30);
    }

    public async Task<bool> IsAvailableAsync(
        Guid hotelId, Guid roomId, DateRange dates,
        CancellationToken ct = default)
    {
        var cacheKey = BuildCacheKey(hotelId, roomId, dates);

        // Проверяем кэш
        if (_cache.TryGetValue(cacheKey, out var entry) && !entry.IsExpired)
        {
            return entry.IsAvailable;
        }

        // Cache miss — вызываем реальный сервис
        var result = await _realService.IsAvailableAsync(hotelId, roomId, dates, ct);

        // Кэшируем результат
        var newEntry = new CacheEntry(result, DateTime.UtcNow.Add(_cacheTtl));
        _cache.AddOrUpdate(cacheKey, newEntry, (_, _) => newEntry);

        return result;
    }

    /// <summary>Инвалидировать кэш для конкретного номера.</summary>
    public void InvalidateRoom(Guid roomId)
    {
        var keysToRemove = _cache.Keys.Where(k => k.Contains(roomId.ToString())).ToList();
        foreach (var key in keysToRemove)
            _cache.TryRemove(key, out _);
    }

    /// <summary>Полностью очистить кэш.</summary>
    public void ClearCache() => _cache.Clear();

    /// <summary>Количество записей в кэше (для диагностики).</summary>
    public int CacheCount => _cache.Count;

    private static string BuildCacheKey(Guid hotelId, Guid roomId, DateRange dates) =>
        $"{hotelId}:{roomId}:{dates.CheckIn:yyyyMMdd}-{dates.CheckOut:yyyyMMdd}";

    // ── Внутренний record для записи кэша ────────────────────
    private sealed record CacheEntry(bool IsAvailable, DateTime ExpiresAt)
    {
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    }
}
