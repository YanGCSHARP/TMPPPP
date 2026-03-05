using MyHotel.Domain.Entities;

namespace MyHotel.Domain.States;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: STATE (Поведенческий #12)
/// ══════════════════════════════════════════════════════════════
///
///  Каждое состояние определяет:
///    • допустимые переходы
///    • поведение при вызове действия (Confirm, Cancel, CheckIn, CheckOut)
///    • имя состояния (для отображения / логирования)
///
///  Конкретные состояния:
///    NewState → PendingPaymentState → ConfirmedState → CheckedInState → CheckedOutState
///                   ↓                       ↓                ↓
///             CancelledState          CancelledState    CancelledState
/// </summary>
public interface IBookingState
{
    string StateName { get; }

    IBookingState SubmitForPayment(Booking booking);
    IBookingState Confirm(Booking booking);
    IBookingState Cancel(Booking booking);
    IBookingState CheckIn(Booking booking);
    IBookingState CheckOut(Booking booking);
}
