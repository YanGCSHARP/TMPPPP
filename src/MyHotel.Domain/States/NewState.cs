using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Начальное состояние. Допускает: SubmitForPayment, Cancel.</summary>
public class NewState : IBookingState
{
    public string StateName => "New";

    public IBookingState SubmitForPayment(Booking booking) =>
        new PendingPaymentState();

    public IBookingState Confirm(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot confirm booking — payment has not been submitted yet.");

    public IBookingState Cancel(Booking booking) =>
        new CancelledState();

    public IBookingState CheckIn(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot check in — booking is not confirmed.");

    public IBookingState CheckOut(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot check out — guest has not checked in.");
}
