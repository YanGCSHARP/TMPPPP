using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Подтверждено. Допускает: CheckIn, Cancel.</summary>
public class ConfirmedState : IBookingState
{
    public string StateName => "Confirmed";

    public IBookingState SubmitForPayment(Booking booking) =>
        throw new InvalidOperationException(
            "Booking is already confirmed and paid.");

    public IBookingState Confirm(Booking booking) =>
        throw new InvalidOperationException(
            "Booking is already confirmed.");

    public IBookingState Cancel(Booking booking) =>
        new CancelledState();

    public IBookingState CheckIn(Booking booking) =>
        new CheckedInState();

    public IBookingState CheckOut(Booking booking) =>
        throw new InvalidOperationException(
            "Cannot check out — guest has not checked in yet.");
}
