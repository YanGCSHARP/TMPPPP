using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Builders;
using MyHotel.Domain.Composite;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Enums;
using MyHotel.Domain.Events;
using MyHotel.Domain.Repositories;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Commands;

/// <summary>
/// Command: создание бронирования. Инкапсулирует весь flow:
///   сборка Booking → расчёт цены → оплата → подтверждение → сохранение → событие.
/// UndoAsync = отмена брони + возврат средств.
/// </summary>
public class CreateReservationCommand : IBookingCommand
{
    private readonly BookingRequestDto _request;
    private readonly ICustomerRepository _customers;
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly IRoomAvailabilityService _availability;
    private readonly IRoomPricingService _pricing;
    private readonly IPaymentGateway _payment;
    private readonly IDomainEventPublisher _events;

    // Результат выполнения (для Undo и для внешнего доступа)
    private Booking? _createdBooking;
    private PaymentResultDto? _paymentResult;

    /// <summary>Созданное бронирование (доступно после Execute).</summary>
    public Booking? CreatedBooking => _createdBooking;
    public PaymentResultDto? PaymentResult => _paymentResult;

    public string CommandName => "CreateReservation";

    public CreateReservationCommand(
        BookingRequestDto request,
        ICustomerRepository customers,
        IRoomRepository rooms,
        IBookingRepository bookings,
        IRoomAvailabilityService availability,
        IRoomPricingService pricing,
        IPaymentGateway payment,
        IDomainEventPublisher events)
    {
        _request = request ?? throw new ArgumentNullException(nameof(request));
        _customers = customers;
        _rooms = rooms;
        _bookings = bookings;
        _availability = availability;
        _pricing = pricing;
        _payment = payment;
        _events = events;
    }

    public async Task ExecuteAsync(CancellationToken ct = default)
    {
        // 1. Получаем клиента и номер
        var customer = await _customers.GetByIdAsync(_request.CustomerId, ct)
            ?? throw new InvalidOperationException($"Customer {_request.CustomerId} not found.");

        var room = await _rooms.GetByIdAsync(_request.RoomId, ct)
            ?? throw new InvalidOperationException($"Room {_request.RoomId} not found.");

        var dates = new DateRange(_request.CheckIn, _request.CheckOut);

        // 2. Проверяем доступность
        var isAvailable = await _availability.IsAvailableAsync(
            _request.HotelId, _request.RoomId, dates, ct);
        if (!isAvailable)
            throw new InvalidOperationException(
                $"Room {room.RoomNumber} is not available for {dates}.");

        // 3. ПАТТЕРН: BUILDER + DIRECTOR — сборка бронирования через Director
        var builder = new BookingBuilder();
        var director = new BookingDirector(builder);

        var booking = _request.Type switch
        {
            BookingType.Corporate => director.BuildCorporateBooking(customer, room, dates, _request.NumberOfGuests),
            BookingType.Group => director.BuildGroupBooking(customer, room, dates, _request.NumberOfGuests),
            _ => director.BuildStandardBooking(customer, room, dates, _request.NumberOfGuests)
        };

        foreach (var extra in _request.Extras) booking.AddExtra(extra);
        foreach (var req in _request.SpecialRequests) booking.AddSpecialRequest(req);

        // ПАТТЕРН: COMPOSITE — привязываем структуру комнат
        booking.SetRoomComponent(new SingleRoomComponent(room));

        // 4. Расчёт цены (Strategy + Decorator chain)
        var totalPrice = _pricing.CalculatePrice(booking);
        booking.SetTotalPrice(totalPrice);

        // 5. Переход в PendingPayment (State pattern)
        booking.SubmitForPayment();

        // 6. Платёж (Adapter)
        _paymentResult = await _payment.ChargeAsync(
            booking.Id, totalPrice, _request.PaymentMethod, ct);

        if (!_paymentResult.Success)
        {
            booking.Cancel();
            throw new InvalidOperationException($"Payment failed: {_paymentResult.ErrorMessage}");
        }

        // 7. Подтверждение (State: PendingPayment → Confirmed)
        booking.Confirm();

        // 8. Обновляем номер
        room.SetAvailability(false);
        await _rooms.UpdateAsync(room, ct);

        // 9. Сохраняем
        await _bookings.AddAsync(booking, ct);

        // 10. Публикуем событие (Observer)
        var evt = new ReservationCreatedEvent(booking.Id, customer.Id, room.Id);
        booking.AddDomainEvent(evt);
        await _events.PublishAsync(evt, ct);

        var confirmedEvt = new ReservationConfirmedEvent(booking.Id, customer.Id);
        booking.AddDomainEvent(confirmedEvt);
        await _events.PublishAsync(confirmedEvt, ct);

        _createdBooking = booking;
    }

    public async Task UndoAsync(CancellationToken ct = default)
    {
        if (_createdBooking is null)
            throw new InvalidOperationException("Nothing to undo — command has not been executed.");

        // Отменяем бронь
        _createdBooking.Cancel();
        await _bookings.UpdateAsync(_createdBooking, ct);

        // Возвращаем оплату
        if (_paymentResult?.Success == true && _paymentResult.TransactionId is not null)
        {
            await _payment.RefundAsync(
                _paymentResult.TransactionId,
                _createdBooking.TotalPrice, ct);
        }

        // Освобождаем номер
        if (_createdBooking.Room is not null)
        {
            _createdBooking.Room.SetAvailability(true);
            await _rooms.UpdateAsync(_createdBooking.Room, ct);
        }

        // Публикуем событие отмены
        var cancelEvt = new ReservationCancelledEvent(
            _createdBooking.Id, _createdBooking.CustomerId, "Undo: CreateReservation rolled back");
        await _events.PublishAsync(cancelEvt, ct);
    }
}
