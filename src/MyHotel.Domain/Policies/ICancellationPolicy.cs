using MyHotel.Domain.Entities;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Policies;

/// <summary>
/// Политика отмены бронирования, создаваемая Abstract Factory.
/// </summary>
public interface ICancellationPolicy
{
    string PolicyDescription { get; }

    /// <summary>Можно ли отменить бронирование без штрафа.</summary>
    bool CanCancelFree(Booking booking);

    /// <summary>Размер штрафа при отмене.</summary>
    Money CalculatePenalty(Booking booking);
}
