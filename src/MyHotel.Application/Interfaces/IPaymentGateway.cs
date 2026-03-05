using MyHotel.Application.DTOs;
using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Application.Interfaces;

/// <summary>
/// Интерфейс платёжного шлюза (реализуется через Adapter в Infrastructure).
/// </summary>
public interface IPaymentGateway
{
    Task<PaymentResultDto> ChargeAsync(
        Guid bookingId,
        Money amount,
        PaymentMethod method,
        CancellationToken ct = default);

    Task<PaymentResultDto> RefundAsync(
        string transactionId,
        Money amount,
        CancellationToken ct = default);
}
