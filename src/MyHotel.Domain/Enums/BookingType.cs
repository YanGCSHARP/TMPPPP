namespace MyHotel.Domain.Enums;

/// <summary>
/// Тип бронирования — определяет, какая фабрика (Factory Method) создаёт бронь.
/// </summary>
public enum BookingType
{
    Standard = 0,
    Group = 1,
    Corporate = 2
}
