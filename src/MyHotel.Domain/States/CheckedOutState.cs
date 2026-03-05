using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>Гость выехал. Терминальное состояние — никакие переходы не допускаются.</summary>
public class CheckedOutState : IBookingState
{
    public string StateName => "CheckedOut";

    public IBookingState SubmitForPayment(Booking booking) =>
        throw new InvalidOperationException("Booking is completed — guest has already checked out.");

    public IBookingState Confirm(Booking booking) =>
        throw new InvalidOperationException("Booking is completed — guest has already checked out.");

    public IBookingState Cancel(Booking booking) =>
        throw new InvalidOperationException("Cannot cancel — guest has already checked out.");

    public IBookingState CheckIn(Booking booking) =>
        throw new InvalidOperationException("Booking is completed — guest has already checked out.");

    public IBookingState CheckOut(Booking booking) =>
        throw new InvalidOperationException("Guest has already checked out.");
}
