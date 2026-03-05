using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Builders;
using MyHotel.Domain.Composite;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.TemplateMethod;

/// <summary>
/// Онлайн-бронирование: валидация карты, оплата онлайн, email-уведомление.
/// </summary>
public class OnlineReservationProcessor : ReservationProcessingTemplate
{
    public OnlineReservationProcessor(
        ICustomerRepository customers,
        IRoomRepository rooms,
        IBookingRepository bookings,
        IRoomAvailabilityService availability,
        IRoomPricingService pricing,
        IPaymentGateway payment,
        IDomainEventPublisher events)
        : base(customers, rooms, bookings, availability, pricing, payment, events) { }

    protected override void ValidateRequest(BookingRequestDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.CustomerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required for online booking.");

        if (request.PaymentMethod == PaymentMethod.Cash)
            throw new ArgumentException("Cash payment is not supported for online bookings.");

        if (request.CheckIn <= DateTime.UtcNow.Date)
            throw new ArgumentException("Online booking requires future check-in date.");
    }

    protected override Booking BuildBooking(
        Customer customer, Room room, DateRange dates, BookingRequestDto request)
    {
        // ПАТТЕРН: BUILDER + DIRECTOR — Director выбирает рецепт по типу бронирования
        var builder = new BookingBuilder();
        var director = new BookingDirector(builder);

        var booking = request.Type switch
        {
            BookingType.Corporate => director.BuildCorporateBooking(customer, room, dates, request.NumberOfGuests),
            BookingType.Group => director.BuildGroupBooking(customer, room, dates, request.NumberOfGuests),
            _ => director.BuildStandardBooking(customer, room, dates, request.NumberOfGuests)
        };

        foreach (var extra in request.Extras) booking.AddExtra(extra);
        foreach (var req in request.SpecialRequests) booking.AddSpecialRequest(req);

        booking.AddSpecialRequest("Online booking — digital confirmation sent");

        // ПАТТЕРН: COMPOSITE — привязываем структуру комнат
        booking.SetRoomComponent(new SingleRoomComponent(room));

        return booking;
    }

    protected override async Task<PaymentResultDto> ProcessPaymentAsync(
        Booking booking, BookingRequestDto request, CancellationToken ct)
    {
        // Онлайн: полная предоплата через Adapter
        return await Payment.ChargeAsync(
            booking.Id, booking.TotalPrice, request.PaymentMethod, ct);
    }

    protected override Task OnBookingCompletedAsync(Booking booking, CancellationToken ct)
    {
        Console.WriteLine($"[ONLINE] Booking {booking.Id} completed. Email confirmation queued.");
        return Task.CompletedTask;
    }
}
