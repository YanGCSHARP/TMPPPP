using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;
using MyHotel.Domain.Singleton;
using MyHotel.Domain.Prototypes;
using MyHotel.Domain.Composite;
using MyHotel.Domain.States;

namespace MyHotel.Domain.Entities;

/// <summary>
/// Бронирование — центральная сущность системы.
/// Реализует IPrototype для паттерна Prototype («повторить бронирование»).
/// Создаётся через Factory Method (BookingFactory) или Builder (BookingBuilder).
/// Может ссылаться на одиночный номер или пакет через IRoomComponent (Composite).
/// Жизненный цикл управляется паттерном State (IBookingState).
/// </summary>
public class Booking : EntityBase, IPrototype<Booking>
{
    // ── Связи ─────────────────────────────────────────────────
    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    public Guid RoomId { get; private set; }
    public Room? Room { get; private set; }

    /// <summary>
    /// Composite: бронирование может ссылаться на одиночный номер (SingleRoomComponent)
    /// или на пакет услуг (RoomPackageComponent). По умолчанию — null, устанавливается
    /// через SetRoomComponent().
    /// </summary>
    public IRoomComponent? RoomComponent { get; private set; }

    // ── State (поведенческий паттерн #12) ─────────────────────
    private IBookingState _state = null!;
    /// <summary>Текущее состояние (State pattern). Определяет допустимые переходы.</summary>
    public IBookingState CurrentState => _state;

    // ── Основные атрибуты ─────────────────────────────────────
    public DateRange Dates { get; private set; } = null!;
    public Money TotalPrice { get; private set; } = null!;
    public BookingStatus Status { get; private set; }
    public BookingType Type { get; private set; }
    public int NumberOfGuests { get; private set; }
    public decimal DiscountPercent { get; private set; }

    private readonly List<string> _extras = new();
    public IReadOnlyList<string> Extras => _extras.AsReadOnly();

    private readonly List<string> _specialRequests = new();
    public IReadOnlyList<string> SpecialRequests => _specialRequests.AsReadOnly();

    public DateTime CreatedAt { get; private set; }
    public DateTime? ModifiedAt { get; private set; }

    // ── Конструкторы ──────────────────────────────────────────

    /// <summary>Для ORM / сериализации.</summary>
    private Booking() : base() { }

    /// <summary>Основной конструктор.</summary>
    public Booking(Customer customer, Room room, DateRange dates,
                   int numberOfGuests,
                   BookingType type = BookingType.Standard)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        CustomerId = customer.Id;
        Room = room ?? throw new ArgumentNullException(nameof(room));
        RoomId = room.Id;
        Dates = dates ?? throw new ArgumentNullException(nameof(dates));

        if (numberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be positive.", nameof(numberOfGuests));

        NumberOfGuests = numberOfGuests;
        Type = type;
        Status = BookingStatus.New;
        _state = new NewState();

        // Singleton: начальная цена по умолчанию берёт валюту из конфигурации
        var config = HotelConfigurationManager.Instance;
        TotalPrice = Money.Zero(config.DefaultCurrency);
        DiscountPercent = 0;
        CreatedAt = DateTime.UtcNow;
    }

    // ── Мутации ───────────────────────────────────────────────

    public void ApplyDiscount(decimal percent)
    {
        if (percent < 0 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent),
                "Discount must be between 0 and 100.");
        DiscountPercent = percent;
        Touch();
    }

    public void AddExtra(string extra)
    {
        if (!string.IsNullOrWhiteSpace(extra))
        {
            _extras.Add(extra);
            Touch();
        }
    }

    public void AddSpecialRequest(string request)
    {
        if (!string.IsNullOrWhiteSpace(request))
        {
            _specialRequests.Add(request);
            Touch();
        }
    }

    public void SetTotalPrice(Money price)
    {
        TotalPrice = price ?? throw new ArgumentNullException(nameof(price));
        Touch();
    }

    /// <summary>Composite: привязать компонент (одиночный номер или пакет).</summary>
    public void SetRoomComponent(IRoomComponent component)
    {
        RoomComponent = component ?? throw new ArgumentNullException(nameof(component));
        Touch();
    }

    /// <summary>Обновить даты бронирования (для команды ModifyReservationDates).</summary>
    public void UpdateDates(DateRange newDates)
    {
        Dates = newDates ?? throw new ArgumentNullException(nameof(newDates));
        Touch();
    }

    // ── Переходы статуса через State pattern ──────────────────

    public void SubmitForPayment()
    {
        _state = _state.SubmitForPayment(this);
        Status = BookingStatus.PendingPayment;
        Touch();
    }

    public void Confirm()
    {
        _state = _state.Confirm(this);
        Status = BookingStatus.Confirmed;
        Touch();
    }

    public void CheckIn()
    {
        _state = _state.CheckIn(this);
        Status = BookingStatus.CheckedIn;
        Touch();
    }

    public void CheckOut()
    {
        _state = _state.CheckOut(this);
        Status = BookingStatus.CheckedOut;
        Touch();
    }

    public void Cancel()
    {
        _state = _state.Cancel(this);
        Status = BookingStatus.Cancelled;
        Touch();
    }

    // ── Prototype ─────────────────────────────────────────────

    /// <summary>
    /// Создаёт копию бронирования с новым Id и статусом New.
    /// </summary>
    public Booking Clone()
    {
        var clone = new Booking(Customer!, Room!, Dates, NumberOfGuests, Type);
        CopyDetailsTo(clone);
        return clone;
    }

    /// <summary>Клонирует бронирование с новыми датами.</summary>
    public Booking CloneWithNewDates(DateRange newDates)
    {
        ArgumentNullException.ThrowIfNull(newDates);
        var clone = new Booking(Customer!, Room!, newDates, NumberOfGuests, Type);
        CopyDetailsTo(clone);
        return clone;
    }

    /// <summary>«Повторить бронирование» — новый гость, новые даты.</summary>
    public Booking CloneForCustomer(Customer newCustomer, DateRange newDates)
    {
        ArgumentNullException.ThrowIfNull(newCustomer);
        ArgumentNullException.ThrowIfNull(newDates);
        var clone = new Booking(newCustomer, Room!, newDates, NumberOfGuests, Type);
        CopyDetailsTo(clone);
        return clone;
    }

    // ── Helpers ───────────────────────────────────────────────

    private void CopyDetailsTo(Booking target)
    {
        if (DiscountPercent > 0) target.ApplyDiscount(DiscountPercent);
        foreach (var extra in _extras) target.AddExtra(extra);
        foreach (var req in _specialRequests) target.AddSpecialRequest(req);
    }

    private void Touch() => ModifiedAt = DateTime.UtcNow;
}
