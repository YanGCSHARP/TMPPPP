using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Ожидание оплаты. Допускает: Confirm (после оплаты), Cancel.</summary>
public class PendingPaymentState : IBookingState
{
    public string StateName => "PendingPayment";

    public IBookingState SubmitForPayment(Booking booking) =>
        throw new InvalidOperationException(
            "Payment has already been submitted.");

    public IBookingState Confirm(Booking booking) =>
        new ConfirmedState();

    public IBookingState Cancel(Booking booking) =>
        new CancelledState();

    public IBookingState CheckIn(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot check in — booking is not yet confirmed.");

    public IBookingState CheckOut(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot check out — guest has not checked in.");
}
