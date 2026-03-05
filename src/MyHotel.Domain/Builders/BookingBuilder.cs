using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Builders;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: BUILDER (Порождающий #4)
/// ══════════════════════════════════════════════════════════════
///
///  Пошаговое конструирование сложного объекта Booking
///  через Fluent API. Builder накапливает данные, метод Build()
///  создаёт итоговый объект.
///
///  BookingDirector задаёт готовые «рецепты» сборки
///  (стандартная, корпоративная, VIP-бронь).
/// ══════════════════════════════════════════════════════════════
/// </summary>
public class BookingBuilder
{
    private Customer? _customer;
    private Room? _room;
    private DateRange? _dates;
    private int _numberOfGuests = 1;
    private BookingType _type = BookingType.Standard;
    private Money? _totalPrice;
    private decimal _discountPercent;
    private readonly List<string> _extras = new();
    private readonly List<string> _specialRequests = new();

    // ── Fluent setters ────────────────────────────────────────

    public BookingBuilder SetCustomer(Customer customer)
    {
        _customer = customer;
        return this;
    }

    public BookingBuilder SetRoom(Room room)
    {
        _room = room;
        return this;
    }

    public BookingBuilder SetDates(DateRange dates)
    {
        _dates = dates;
        return this;
    }

    public BookingBuilder SetDates(DateTime checkIn, DateTime checkOut)
    {
        _dates = new DateRange(checkIn, checkOut);
        return this;
    }

    public BookingBuilder SetNumberOfGuests(int count)
    {
        _numberOfGuests = count;
        return this;
    }

    public BookingBuilder SetType(BookingType type)
    {
        _type = type;
        return this;
    }

    public BookingBuilder SetTotalPrice(Money price)
    {
        _totalPrice = price;
        return this;
    }

    public BookingBuilder ApplyDiscount(decimal percent)
    {
        _discountPercent = percent;
        return this;
    }

    public BookingBuilder AddExtra(string extra)
    {
        if (!string.IsNullOrWhiteSpace(extra))
            _extras.Add(extra);
        return this;
    }

    public BookingBuilder AddExtras(IEnumerable<string> extras)
    {
        foreach (var e in extras) AddExtra(e);
        return this;
    }

    public BookingBuilder AddSpecialRequest(string request)
    {
        if (!string.IsNullOrWhiteSpace(request))
            _specialRequests.Add(request);
        return this;
    }

    // ── Build ─────────────────────────────────────────────────

    public Booking Build()
    {
        if (_customer is null)
            throw new InvalidOperationException("Customer is required.");
        if (_room is null)
            throw new InvalidOperationException("Room is required.");
        if (_dates is null)
            throw new InvalidOperationException("Dates are required.");

        var booking = new Booking(_customer, _room, _dates, _numberOfGuests, _type);

        if (_discountPercent > 0)
            booking.ApplyDiscount(_discountPercent);

        foreach (var extra in _extras)
            booking.AddExtra(extra);

        foreach (var request in _specialRequests)
            booking.AddSpecialRequest(request);

        if (_totalPrice is not null)
            booking.SetTotalPrice(_totalPrice);

        return booking;
    }

    /// <summary>Сбрасывает Builder для повторного использования.</summary>
    public BookingBuilder Reset()
    {
        _customer = null;
        _room = null;
        _dates = null;
        _numberOfGuests = 1;
        _type = BookingType.Standard;
        _totalPrice = null;
        _discountPercent = 0;
        _extras.Clear();
        _specialRequests.Clear();
        return this;
    }
}
