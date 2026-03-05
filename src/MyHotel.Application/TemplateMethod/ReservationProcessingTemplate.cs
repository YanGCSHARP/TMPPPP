using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.TemplateMethod;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: TEMPLATE METHOD (Поведенческий #15)
/// ══════════════════════════════════════════════════════════════
///
///  Определяет скелет алгоритма обработки бронирования.
///  Конкретные шаги переопределяются в подклассах:
///    • OnlineReservationProcessor   — онлайн-бронь (карта + email)
///    • WalkInReservationProcessor   — бронь на стойке (наличные + чек)
///
///  Скелет:
///    ValidateRequest → CheckAvailability → BuildBooking →
///    ApplyPricing → ProcessPayment → PersistBooking → PublishEvents
/// </summary>
public abstract class ReservationProcessingTemplate
{
    protected readonly ICustomerRepository Customers;
    protected readonly IRoomRepository Rooms;
    protected readonly IBookingRepository Bookings;
    protected readonly IRoomAvailabilityService Availability;
    protected readonly IRoomPricingService Pricing;
    protected readonly IPaymentGateway Payment;
    protected readonly IDomainEventPublisher Events;

    protected ReservationProcessingTemplate(
        ICustomerRepository customers,
        IRoomRepository rooms,
        IBookingRepository bookings,
        IRoomAvailabilityService availability,
        IRoomPricingService pricing,
        IPaymentGateway payment,
        IDomainEventPublisher events)
    {
        Customers = customers;
        Rooms = rooms;
        Bookings = bookings;
        Availability = availability;
        Pricing = pricing;
        Payment = payment;
        Events = events;
    }

    /// <summary>
    /// Template Method — финальный скелет алгоритма (не переопределяется).
    /// </summary>
    public async Task<Booking> ProcessAsync(
        BookingRequestDto request, CancellationToken ct = default)
    {
        // 1. Валидация (абстрактный/виртуальный шаг)
        ValidateRequest(request);

        // 2. Загрузка данных
        var customer = await Customers.GetByIdAsync(request.CustomerId, ct)
            ?? throw new InvalidOperationException($"Customer {request.CustomerId} not found.");

        var room = await Rooms.GetByIdAsync(request.RoomId, ct)
            ?? throw new InvalidOperationException($"Room {request.RoomId} not found.");

        var dates = new DateRange(request.CheckIn, request.CheckOut);

        // 3. Проверка доступности (виртуальный шаг)
        await CheckAvailabilityAsync(request.HotelId, request.RoomId, dates, ct);

        // 4. Сборка Booking (абстрактный шаг)
        var booking = BuildBooking(customer, room, dates, request);

        // 5. Дополнительная подготовка (hook, виртуальный)
        await PrepareBookingAsync(booking, request, ct);

        // 6. Расчёт цены
        var totalPrice = ApplyPricing(booking);
        booking.SetTotalPrice(totalPrice);

        // 7. Перевод в ожидание оплаты
        booking.SubmitForPayment();

        // 8. Обработка платежа (абстрактный шаг)
        var paymentResult = await ProcessPaymentAsync(booking, request, ct);
        if (!paymentResult.Success)
        {
            booking.Cancel();
            throw new InvalidOperationException($"Payment failed: {paymentResult.ErrorMessage}");
        }

        // 9. Подтверждение
        booking.Confirm();

        // 10. Сохранение
        await PersistBookingAsync(booking, room, ct);

        // 11. Публикация событий (виртуальный шаг)
        await PublishEventsAsync(booking, ct);

        // 12. Завершающие действия (hook)
        await OnBookingCompletedAsync(booking, ct);

        return booking;
    }

    // ── Абстрактные шаги (ОБЯЗАТЕЛЬНО переопределить) ─────────

    /// <summary>Валидация запроса (разные требования для online/walk-in).</summary>
    protected abstract void ValidateRequest(BookingRequestDto request);

    /// <summary>Конструирование Booking (разные стратегии сборки).</summary>
    protected abstract Booking BuildBooking(
        Customer customer, Room room, DateRange dates, BookingRequestDto request);

    /// <summary>Обработка платежа (карта vs. наличные).</summary>
    protected abstract Task<PaymentResultDto> ProcessPaymentAsync(
        Booking booking, BookingRequestDto request, CancellationToken ct);

    // ── Виртуальные шаги (можно переопределить) ───────────────

    /// <summary>Проверка доступности. По умолчанию — через IRoomAvailabilityService.</summary>
    protected virtual async Task CheckAvailabilityAsync(
        Guid hotelId, Guid roomId, DateRange dates, CancellationToken ct)
    {
        var isAvailable = await Availability.IsAvailableAsync(hotelId, roomId, dates, ct);
        if (!isAvailable)
            throw new InvalidOperationException($"Room {roomId} is not available for {dates}.");
    }

    /// <summary>Расчёт цены. По умолчанию — через IRoomPricingService (Decorator chain).</summary>
    protected virtual Money ApplyPricing(Booking booking)
    {
        return Pricing.CalculatePrice(booking);
    }

    /// <summary>Сохранение. По умолчанию — помечаем номер как занятый + сохраняем бронь.</summary>
    protected virtual async Task PersistBookingAsync(
        Booking booking, Room room, CancellationToken ct)
    {
        room.SetAvailability(false);
        await Rooms.UpdateAsync(room, ct);
        await Bookings.AddAsync(booking, ct);
    }

    /// <summary>Публикация событий (Observer). По умолчанию — ReservationCreated + Confirmed.</summary>
    protected virtual async Task PublishEventsAsync(Booking booking, CancellationToken ct)
    {
        var createdEvt = new Domain.Events.ReservationCreatedEvent(
            booking.Id, booking.CustomerId, booking.RoomId);
        booking.AddDomainEvent(createdEvt);
        await Events.PublishAsync(createdEvt, ct);

        var confirmedEvt = new Domain.Events.ReservationConfirmedEvent(
            booking.Id, booking.CustomerId);
        booking.AddDomainEvent(confirmedEvt);
        await Events.PublishAsync(confirmedEvt, ct);
    }

    // ── Hooks (пустые по умолчанию) ──────────────────────────

    /// <summary>Подготовка перед расчётом цены (hook).</summary>
    protected virtual Task PrepareBookingAsync(
        Booking booking, BookingRequestDto request, CancellationToken ct) =>
        Task.CompletedTask;

    /// <summary>Завершающие действия после успешного бронирования (hook).</summary>
    protected virtual Task OnBookingCompletedAsync(
        Booking booking, CancellationToken ct) =>
        Task.CompletedTask;
}
