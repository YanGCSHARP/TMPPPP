using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Бронирование отменено. Терминальное состояние.</summary>
public class CancelledState : IBookingState
{
    public string StateName => "Cancelled";

    public IBookingState SubmitForPayment(Booking booking) =>
        throw new InvalidOperationException("Cannot process — booking has been cancelled.");

    public IBookingState Confirm(Booking booking) =>
        throw new InvalidOperationException("Cannot confirm — booking has been cancelled.");

    public IBookingState Cancel(Booking booking) =>
        throw new InvalidOperationException("Booking is already cancelled.");

    public IBookingState CheckIn(Booking booking) =>
        throw new InvalidOperationException("Cannot check in — booking has been cancelled.");

    public IBookingState CheckOut(Booking booking) =>
        throw new InvalidOperationException("Cannot check out — booking has been cancelled.");
}
