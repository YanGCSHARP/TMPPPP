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
/// Walk-in бронирование: гость на стойке регистрации.
/// Поддерживает наличные, упрощённая валидация, печать чека.
/// </summary>
public class WalkInReservationProcessor : ReservationProcessingTemplate
{
    public WalkInReservationProcessor(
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

        if (request.NumberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be positive.");

        // Walk-in: можно заселяться сегодня
        if (request.CheckIn < DateTime.UtcNow.Date)
            throw new ArgumentException("Check-in date cannot be in the past.");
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

        booking.AddSpecialRequest("Walk-in booking — passport verified at reception");

        // ПАТТЕРН: COMPOSITE — привязываем структуру комнат
        booking.SetRoomComponent(new SingleRoomComponent(room));

        return booking;
    }

    protected override async Task<PaymentResultDto> ProcessPaymentAsync(
        Booking booking, BookingRequestDto request, CancellationToken ct)
    {
        if (request.PaymentMethod == PaymentMethod.Cash)
        {
            // Наличные: сразу помечаем как оплаченного
            Console.WriteLine($"[WALK-IN] Cash payment received for booking {booking.Id}");
            return PaymentResultDto.Successful(
                $"CASH-{Guid.NewGuid():N}",
                booking.TotalPrice.Amount,
                booking.TotalPrice.Currency);
        }

        // Карта — через Adapter
        return await Payment.ChargeAsync(
            booking.Id, booking.TotalPrice, request.PaymentMethod, ct);
    }

    /// <summary>Walk-in: дополнительная подготовка — немедленный check-in.</summary>
    protected override Task PrepareBookingAsync(
        Booking booking, BookingRequestDto request, CancellationToken ct)
    {
        booking.AddSpecialRequest("Express check-in at front desk");
        return Task.CompletedTask;
    }

    protected override Task OnBookingCompletedAsync(Booking booking, CancellationToken ct)
    {
        Console.WriteLine($"[WALK-IN] Booking {booking.Id} completed. Receipt printed at reception.");
        return Task.CompletedTask;
    }
}
