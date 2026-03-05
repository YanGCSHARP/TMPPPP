namespace MyHotel.Domain.ValueObjects;

/// <summary>
/// Value Object для диапазона дат проживания (check-in / check-out).
/// </summary>
public sealed class DateRange : IEquatable<DateRange>
{
    public DateTime CheckIn { get; }
    public DateTime CheckOut { get; }
    public int Nights => (CheckOut - CheckIn).Days;

    public DateRange(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out date must be after check-in date.");

        CheckIn = checkIn.Date;
        CheckOut = checkOut.Date;
    }

    /// <summary>Проверяет пересечение двух диапазонов дат.</summary>
    public bool Overlaps(DateRange other) =>
        CheckIn < other.CheckOut && other.CheckIn < CheckOut;

    /// <summary>Проверяет, попадает ли дата в диапазон.</summary>
    public bool Contains(DateTime date) =>
        date.Date >= CheckIn && date.Date < CheckOut;

    /// <summary>Возвращает true, если диапазон содержит выходные дни.</summary>
    public bool ContainsWeekend()
    {
        for (var d = CheckIn; d < CheckOut; d = d.AddDays(1))
        {
            if (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                return true;
        }
        return false;
    }

    // ── Equality ──────────────────────────────────────────────
    public bool Equals(DateRange? other) =>
        other is not null && CheckIn == other.CheckIn && CheckOut == other.CheckOut;

    public override bool Equals(object? obj) => Equals(obj as DateRange);
    public override int GetHashCode() => HashCode.Combine(CheckIn, CheckOut);
    public override string ToString() => $"{CheckIn:yyyy-MM-dd} → {CheckOut:yyyy-MM-dd} ({Nights} nights)";
}
