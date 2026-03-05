using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Гость заселён. Допускает: CheckOut, Cancel (экстренная).</summary>
public class CheckedInState : IBookingState
{
    public string StateName => "CheckedIn";

    public IBookingState SubmitForPayment(Booking booking) =>
        throw new InvalidOperationException(
            "Guest is already checked in.");

    public IBookingState Confirm(Booking booking) =>
        throw new InvalidOperationException(
            "Booking is already confirmed and guest has checked in.");

    public IBookingState Cancel(Booking booking) =>
        new CancelledState();

    public IBookingState CheckIn(Booking booking) =>
        throw new InvalidOperationException(
            "Guest is already checked in.");

    public IBookingState CheckOut(Booking booking) =>
        new CheckedOutState();
}
