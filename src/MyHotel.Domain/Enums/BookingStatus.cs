namespace MyHotel.Domain.Enums;

/// <summary>
/// Жизненный цикл бронирования (используется паттерном State на следующем этапе).
/// </summary>
public enum BookingStatus
{
    New = 0,
    PendingPayment = 1,
    Confirmed = 2,
    CheckedIn = 3,
    CheckedOut = 4,
    Cancelled = 5
}
