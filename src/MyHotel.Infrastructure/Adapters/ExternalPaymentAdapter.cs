using MyHotel.Application.DTOs;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;
using MyHotel.Infrastructure.ExternalServices;

namespace MyHotel.Infrastructure.Adapters;

/// <summary>
/// ══════════════════════════════════════════════════════════════
///  ПАТТЕРН: ADAPTER (Структурный #7)
/// ══════════════════════════════════════════════════════════════
///
///  Адаптирует вызовы доменного IPaymentGateway к внешнему
///  IExternalPaymentProvider. Транслирует:
///    • Money + PaymentMethod  →  ExternalPaymentRequest (примитивы)
///    • ExternalPaymentResponse →  PaymentResultDto (внутренняя модель)
///
///  При смене провайдера достаточно создать новый адаптер.
/// </summary>
public class ExternalPaymentAdapter : IPaymentGateway
{
    private readonly IExternalPaymentProvider _provider;

    public ExternalPaymentAdapter(IExternalPaymentProvider provider)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    public async Task<PaymentResultDto> ChargeAsync(
        Guid bookingId, Money amount, PaymentMethod method,
        CancellationToken ct = default)
    {
        // Adapt: доменные объекты → DTO внешнего сервиса
        var externalRequest = new ExternalPaymentRequest
        {
            OrderReference = bookingId.ToString(),
            Amount = amount.Amount,
            CurrencyCode = amount.Currency,
            PaymentType = MapPaymentMethod(method),
            Description = $"Booking {bookingId}"
        };

        // Вызов внешнего провайдера
        var externalResponse = await _provider.ProcessPaymentAsync(externalRequest);

        // Adapt: ответ внешнего сервиса → внутренняя модель
        return externalResponse.IsSuccessful
            ? PaymentResultDto.Successful(
                externalResponse.TxnId!,
                externalResponse.ChargedAmount,
                externalResponse.CurrencyCode ?? amount.Currency)
            : PaymentResultDto.Failed(
                externalResponse.Error ?? "Unknown payment error");
    }

    public async Task<PaymentResultDto> RefundAsync(
        string transactionId, Money amount,
        CancellationToken ct = default)
    {
        var externalResponse = await _provider.ProcessRefundAsync(
            transactionId, amount.Amount, amount.Currency);

        return externalResponse.IsSuccessful
            ? PaymentResultDto.Successful(
                externalResponse.TxnId!,
                externalResponse.ChargedAmount,
                externalResponse.CurrencyCode ?? amount.Currency)
            : PaymentResultDto.Failed(
                externalResponse.Error ?? "Unknown refund error");
    }

    /// <summary>Маппинг внутреннего enum → строка для внешнего API.</summary>
    private static string MapPaymentMethod(PaymentMethod method) => method switch
    {
        PaymentMethod.CreditCard   => "credit_card",
        PaymentMethod.DebitCard    => "debit_card",
        PaymentMethod.BankTransfer => "bank_transfer",
        PaymentMethod.Cash         => "cash",
        _ => "other"
    };
}
