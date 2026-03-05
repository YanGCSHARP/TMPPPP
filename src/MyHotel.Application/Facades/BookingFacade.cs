using MyHotel.Application.Commands;
using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Application.TemplateMethod;
using MyHotel.Domain.Builders;
using MyHotel.Domain.Composite;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Events;
using MyHotel.Domain.Factories;
using MyHotel.Domain.Prototypes;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Facades;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: FACADE (Структурный #6)
/// ══════════════════════════════════════════════════════════════
///
///  Единая точка входа для операций с бронированиями.
///  Внутри интегрирует:
///    • Template Method — OnlineReservationProcessor / WalkInReservationProcessor
///    • Command + Invoker — CreateReservationCommand, CancelReservationCommand
///    • Observer — публикация событий через IDomainEventPublisher
///    • Strategy + Decorator — расчёт цены через IRoomPricingService
///    • Adapter — платёж через IPaymentGateway
///    • Proxy — доступность через IRoomAvailabilityService
///    • State — жизненный цикл через IBookingState внутри Booking
/// </summary>
public class BookingFacade
{
    private readonly IRoomAvailabilityService _availability;
    private readonly ICustomerRepository _customers;
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly IRoomPricingService _pricing;
    private readonly IPaymentGateway _payment;
    private readonly IDomainEventPublisher _events;
    private readonly BookingCommandInvoker _invoker;
    private readonly BookingPrototypeRegistry _prototypes;

    public BookingFacade(
        IRoomAvailabilityService availability,
        ICustomerRepository customers,
        IRoomRepository rooms,
        IBookingRepository bookings,
        IRoomPricingService pricing,
        IPaymentGateway payment,
        IDomainEventPublisher events,
        BookingCommandInvoker invoker,
        BookingPrototypeRegistry prototypes)
    {
        _availability = availability;
        _customers = customers;
        _rooms = rooms;
        _bookings = bookings;
        _pricing = pricing;
        _payment = payment;
        _events = events;
        _invoker = invoker;
        _prototypes = prototypes;
    }

    /// <summary>
    /// Создаёт бронирование, выбирая процессор по каналу продаж (Template Method)
    /// и выполняя операцию через Command + Invoker.
    /// </summary>
    public async Task<BookingConfirmationDto> CreateBookingAsync(
        BookingRequestDto request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Template Method: выбираем процессор (online / walk-in)
        ReservationProcessingTemplate processor = IsWalkIn(request)
            ? new WalkInReservationProcessor(
                _customers, _rooms, _bookings, _availability, _pricing, _payment, _events)
            : new OnlineReservationProcessor(
                _customers, _rooms, _bookings, _availability, _pricing, _payment, _events);

        // Выполняем через Template Method
        var booking = await processor.ProcessAsync(request, ct);

        return MapToConfirmation(booking);
    }

    /// <summary>
    /// Альтернативный путь создания через Command + Invoker
    /// (для сценариев, где нужна история / Undo).
    /// </summary>
    public async Task<BookingConfirmationDto> CreateBookingViaCommandAsync(
        BookingRequestDto request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new CreateReservationCommand(
            request, _customers, _rooms, _bookings,
            _availability, _pricing, _payment, _events);

        // Command + Invoker: выполнение с сохранением в историю
        await _invoker.ExecuteAsync(command, ct);

        return MapToConfirmation(command.CreatedBooking!);
    }

    /// <summary>
    /// Отменить бронирование через Command + Invoker.
    /// </summary>
    public async Task CancelBookingAsync(
        Guid bookingId, string reason, CancellationToken ct = default)
    {
        var command = new CancelReservationCommand(
            bookingId, reason, _bookings, _rooms, _payment, _events);

        await _invoker.ExecuteAsync(command, ct);
    }

    /// <summary>
    /// Изменить даты бронирования через Command + Invoker.
    /// </summary>
    public async Task ModifyBookingDatesAsync(
        Guid bookingId, DateRange newDates, CancellationToken ct = default)
    {
        var command = new ModifyReservationDatesCommand(
            bookingId, newDates, _bookings, _availability, _pricing);

        await _invoker.ExecuteAsync(command, ct);
    }

    /// <summary>Откатить последнюю операцию.</summary>
    public async Task UndoLastOperationAsync(CancellationToken ct = default)
    {
        await _invoker.UndoLastAsync(ct);
    }

    /// <summary>Проверить, можно ли откатить операцию.</summary>
    public bool CanUndo => _invoker.CanUndo;

    // ── ПАТТЕРН: PROTOTYPE — повторить существующее бронирование ──

    /// <summary>
    /// Клонировать существующее бронирование с новыми датами (Prototype).
    /// Оригинал сохраняется в реестре прототипов для быстрого повторения.
    /// </summary>
    public async Task<BookingConfirmationDto> RepeatBookingAsync(
        Guid originalBookingId, DateTime newCheckIn, DateTime newCheckOut,
        CancellationToken ct = default)
    {
        var original = await _bookings.GetByIdAsync(originalBookingId, ct)
            ?? throw new InvalidOperationException($"Booking {originalBookingId} not found.");

        // Регистрируем в реестре прототипов
        var prototypeName = $"booking-{originalBookingId}";
        _prototypes.Register(prototypeName, original);

        // Клонируем с новыми датами (Prototype: CloneWithNewDates)
        var newDates = new DateRange(newCheckIn, newCheckOut);
        var clone = _prototypes.CreateFromPrototype(prototypeName, original.Customer!, newDates);

        // ПАТТЕРН: COMPOSITE — привязываем к клону компонент номера
        clone.SetRoomComponent(new SingleRoomComponent(original.Room!));

        // Цена (Strategy + Decorator)
        var totalPrice = _pricing.CalculatePrice(clone);
        clone.SetTotalPrice(totalPrice);

        await _bookings.AddAsync(clone, ct);
        return MapToConfirmation(clone);
    }

    // ── ПАТТЕРН: FACTORY METHOD — создание через выбранную фабрику ──

    /// <summary>
    /// Создать бронирование через Factory Method (Standard / Group / Corporate).
    /// BookingFactory.CreateBooking() является фабричным методом.
    /// </summary>
    public async Task<BookingConfirmationDto> CreateBookingViaFactoryAsync(
        BookingRequestDto request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = await _customers.GetByIdAsync(request.CustomerId, ct)
            ?? throw new InvalidOperationException($"Customer {request.CustomerId} not found.");
        var room = await _rooms.GetByIdAsync(request.RoomId, ct)
            ?? throw new InvalidOperationException($"Room {request.RoomId} not found.");
        var dates = new DateRange(request.CheckIn, request.CheckOut);

        // Проверка доступности (Proxy)
        var isAvailable = await _availability.IsAvailableAsync(request.HotelId, request.RoomId, dates, ct);
        if (!isAvailable)
            throw new InvalidOperationException($"Room {room.RoomNumber} is not available for {dates}.");

        // ПАТТЕРН: FACTORY METHOD — выбираем конкретную фабрику по типу бронирования
        BookingFactory factory = request.Type switch
        {
            BookingType.Group => new GroupBookingFactory(),
            BookingType.Corporate => new CorporateBookingFactory(),
            _ => new StandardBookingFactory()
        };
        var booking = factory.CreateBooking(customer, room, dates, request.NumberOfGuests);

        // ПАТТЕРН: COMPOSITE — привязываем структуру комнат
        booking.SetRoomComponent(new SingleRoomComponent(room));

        // Strategy + Decorator — расчёт цены
        var totalPrice = _pricing.CalculatePrice(booking);
        booking.SetTotalPrice(totalPrice);

        // Adapter — оплата
        booking.SubmitForPayment();
        var paymentResult = await _payment.ChargeAsync(
            booking.Id, totalPrice, request.PaymentMethod, ct);
        if (!paymentResult.Success)
        {
            booking.Cancel();
            throw new InvalidOperationException($"Payment failed: {paymentResult.ErrorMessage}");
        }
        booking.Confirm();

        room.SetAvailability(false);
        await _rooms.UpdateAsync(room, ct);
        await _bookings.AddAsync(booking, ct);

        // Observer
        var evt = new ReservationCreatedEvent(booking.Id, customer.Id, room.Id);
        await _events.PublishAsync(evt, ct);
        var confirmedEvt = new ReservationConfirmedEvent(booking.Id, customer.Id);
        await _events.PublishAsync(confirmedEvt, ct);

        return MapToConfirmation(booking);
    }

    // ── Helpers ───────────────────────────────────────────────

    /// <summary>Walk-in определяется по наличным или check-in = сегодня.</summary>
    private static bool IsWalkIn(BookingRequestDto request) =>
        request.PaymentMethod == PaymentMethod.Cash
        || request.CheckIn.Date == DateTime.UtcNow.Date;

    private static BookingConfirmationDto MapToConfirmation(Booking booking) =>
        new()
        {
            BookingId = booking.Id,
            CustomerId = booking.CustomerId,
            RoomId = booking.RoomId,
            CheckIn = booking.Dates.CheckIn,
            CheckOut = booking.Dates.CheckOut,
            Nights = booking.Dates.Nights,
            NumberOfGuests = booking.NumberOfGuests,
            TotalPrice = booking.TotalPrice.Amount,
            Currency = booking.TotalPrice.Currency,
            Status = booking.Status,
            Type = booking.Type,
            DiscountPercent = booking.DiscountPercent,
            Extras = booking.Extras.ToList(),
            CreatedAt = booking.CreatedAt
        };
}
