namespace MyHotel.Domain.Singleton;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: SINGLETON (Порождающий #1)
/// ══════════════════════════════════════════════════════════════
///
///  Глобальные настройки отельной сети — валюта, налоговая ставка,
///  часовой пояс, лимиты бронирования. Один экземпляр на весь домен.
///
///  Реализация: Lazy&lt;T&gt; гарантирует потокобезопасную
///  ленивую инициализацию без зависимости на ASP.NET / DI.
/// ══════════════════════════════════════════════════════════════
/// </summary>
public sealed class HotelConfigurationManager
{
    // ── Lazy Singleton ────────────────────────────────────────
    private static readonly Lazy<HotelConfigurationManager> _instance =
        new(() => new HotelConfigurationManager());

    /// <summary>Единственный экземпляр.</summary>
    public static HotelConfigurationManager Instance => _instance.Value;

    // ── Свойства конфигурации ─────────────────────────────────
    public string DefaultCurrency { get; private set; }
    public decimal TaxRate { get; private set; }
    public string TimeZoneId { get; private set; }
    public int MaxBookingDays { get; private set; }
    public int MaxGuestsPerRoom { get; private set; }
    public string HotelChainName { get; private set; }

    // ── Приватный конструктор (запрет на new) ──────────────────
    private HotelConfigurationManager()
    {
        DefaultCurrency = "USD";
        TaxRate = 0.18m;                // 18 %
        TimeZoneId = "UTC";
        MaxBookingDays = 30;
        MaxGuestsPerRoom = 4;
        HotelChainName = "MyHotel Chain";
    }

    // ── Fluent-конфигурирование (вызывается один раз при старте) ──

    public HotelConfigurationManager SetDefaultCurrency(string currency)
    {
        DefaultCurrency = currency ?? throw new ArgumentNullException(nameof(currency));
        return this;
    }

    public HotelConfigurationManager SetTaxRate(decimal rate)
    {
        if (rate < 0 || rate > 1)
            throw new ArgumentOutOfRangeException(nameof(rate),
                "Tax rate must be between 0 and 1 (e.g. 0.18 for 18 %).");
        TaxRate = rate;
        return this;
    }

    public HotelConfigurationManager SetTimeZoneId(string timeZoneId)
    {
        TimeZoneId = timeZoneId ?? throw new ArgumentNullException(nameof(timeZoneId));
        return this;
    }

    public HotelConfigurationManager SetMaxBookingDays(int days)
    {
        MaxBookingDays = days > 0
            ? days
            : throw new ArgumentOutOfRangeException(nameof(days));
        return this;
    }

    public HotelConfigurationManager SetMaxGuestsPerRoom(int max)
    {
        MaxGuestsPerRoom = max > 0
            ? max
            : throw new ArgumentOutOfRangeException(nameof(max));
        return this;
    }

    public HotelConfigurationManager SetHotelChainName(string name)
    {
        HotelChainName = name ?? throw new ArgumentNullException(nameof(name));
        return this;
    }

    /// <summary>Удобный batch-конфигуратор.</summary>
    public void Configure(Action<HotelConfigurationManager> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(this);
    }
}
