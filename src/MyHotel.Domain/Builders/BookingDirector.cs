using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Builders;

/// <summary>
/// Director для Builder — содержит готовые «рецепты» сборки бронирований.
/// Знает, в каком порядке вызывать методы Builder'а для разных сценариев.
/// </summary>
public class BookingDirector
{
    private readonly BookingBuilder _builder;

    public BookingDirector(BookingBuilder builder)
    {
        _builder = builder ?? throw new ArgumentNullException(nameof(builder));
    }

    /// <summary>Стандартное бронирование без дополнительных услуг.</summary>
    public Booking BuildStandardBooking(Customer customer, Room room,
                                         DateRange dates, int guests)
    {
        return _builder
            .Reset()
            .SetCustomer(customer)
            .SetRoom(room)
            .SetDates(dates)
            .SetNumberOfGuests(guests)
            .SetType(BookingType.Standard)
            .Build();
    }

    /// <summary>Корпоративное бронирование со скидкой и бизнес-услугами.</summary>
    public Booking BuildCorporateBooking(Customer customer, Room room,
                                          DateRange dates, int guests,
                                          decimal corporateDiscount = 15m)
    {
        return _builder
            .Reset()
            .SetCustomer(customer)
            .SetRoom(room)
            .SetDates(dates)
            .SetNumberOfGuests(guests)
            .SetType(BookingType.Corporate)
            .ApplyDiscount(corporateDiscount)
            .AddExtra("Late checkout")
            .AddExtra("Business center access")
            .AddExtra("Express check-in")
            .AddSpecialRequest("Corporate rate applied — invoice required")
            .Build();
    }

    /// <summary>VIP-бронирование с максимальным набором услуг.</summary>
    public Booking BuildVipBooking(Customer customer, Room room,
                                    DateRange dates, int guests)
    {
        return _builder
            .Reset()
            .SetCustomer(customer)
            .SetRoom(room)
            .SetDates(dates)
            .SetNumberOfGuests(guests)
            .SetType(BookingType.Standard)
            .ApplyDiscount(10m)
            .AddExtra("Welcome champagne")
            .AddExtra("Spa access")
            .AddExtra("Airport transfer")
            .AddExtra("Room upgrade if available")
            .AddSpecialRequest("VIP treatment — priority service")
            .Build();
    }

    /// <summary>Групповое бронирование с минимальным количеством гостей.</summary>
    public Booking BuildGroupBooking(Customer customer, Room room,
                                      DateRange dates, int guests)
    {
        return _builder
            .Reset()
            .SetCustomer(customer)
            .SetRoom(room)
            .SetDates(dates)
            .SetNumberOfGuests(guests)
            .SetType(BookingType.Group)
            .ApplyDiscount(10m)
            .AddSpecialRequest($"Group booking for {guests} guests — adjacent rooms preferred")
            .Build();
    }
}
