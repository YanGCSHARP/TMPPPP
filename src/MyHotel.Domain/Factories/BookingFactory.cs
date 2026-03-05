using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Factories;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: FACTORY METHOD (Порождающий #2)
/// ══════════════════════════════════════════════════════════════
///
///  Абстрактный «создатель» бронирований.
///  Фабричный метод CreateBookingCore() переопределяется в подклассах:
///    • StandardBookingFactory  — обычная бронь
///    • GroupBookingFactory     — групповая (≥ N гостей)
///    • CorporateBookingFactory — корпоративная со скидкой
///
///  Метод CreateBooking() содержит общую логику (валидация),
///  а CreateBookingCore() — «точка расширения».
/// ══════════════════════════════════════════════════════════════
/// </summary>
public abstract class BookingFactory
{
    /// <summary>
    /// Публичный шаблон: валидация + вызов фабричного метода.
    /// </summary>
    public Booking CreateBooking(Customer customer, Room room,
                                  DateRange dates, int numberOfGuests)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(dates);
        if (numberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be positive.",
                nameof(numberOfGuests));

        return CreateBookingCore(customer, room, dates, numberOfGuests);
    }

    /// <summary>Фабричный метод — каждая подфабрика создаёт свой тип брони.</summary>
    protected abstract Booking CreateBookingCore(
        Customer customer, Room room, DateRange dates, int numberOfGuests);
}

// ── Concrete Creators ─────────────────────────────────────────

/// <summary>Стандартное бронирование без доп. логики.</summary>
public class StandardBookingFactory : BookingFactory
{
    protected override Booking CreateBookingCore(
        Customer customer, Room room, DateRange dates, int numberOfGuests)
    {
        return new Booking(customer, room, dates, numberOfGuests, BookingType.Standard);
    }
}

/// <summary>
/// Групповое бронирование: требует минимальное количество гостей,
/// автоматически добавляет спец-запрос.
/// </summary>
public class GroupBookingFactory : BookingFactory
{
    private readonly int _minimumGroupSize;

    public GroupBookingFactory(int minimumGroupSize = 5)
    {
        _minimumGroupSize = minimumGroupSize > 0
            ? minimumGroupSize
            : throw new ArgumentOutOfRangeException(nameof(minimumGroupSize));
    }

    protected override Booking CreateBookingCore(
        Customer customer, Room room, DateRange dates, int numberOfGuests)
    {
        if (numberOfGuests < _minimumGroupSize)
            throw new InvalidOperationException(
                $"Group booking requires at least {_minimumGroupSize} guests, " +
                $"but {numberOfGuests} were provided.");

        var booking = new Booking(customer, room, dates, numberOfGuests, BookingType.Group);
        booking.AddSpecialRequest($"Group booking — block adjacent rooms for {numberOfGuests} guests");
        booking.ApplyDiscount(10m); // 10 % групповая скидка
        return booking;
    }
}

/// <summary>
/// Корпоративное бронирование: фиксированная корпоративная скидка
/// и дополнительные услуги.
/// </summary>
public class CorporateBookingFactory : BookingFactory
{
    private readonly decimal _corporateDiscountPercent;

    public CorporateBookingFactory(decimal discountPercent = 15m)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent));
        _corporateDiscountPercent = discountPercent;
    }

    protected override Booking CreateBookingCore(
        Customer customer, Room room, DateRange dates, int numberOfGuests)
    {
        var booking = new Booking(customer, room, dates, numberOfGuests, BookingType.Corporate);
        booking.ApplyDiscount(_corporateDiscountPercent);
        booking.AddSpecialRequest("Corporate rate applied");
        booking.AddExtra("Late checkout");
        booking.AddExtra("Business center access");
        return booking;
    }
}
