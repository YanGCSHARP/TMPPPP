namespace MyHotel.Infrastructure.ExternalServices;

/// <summary>
/// Симуляция внешнего платёжного провайдера (для демо / тестов).
/// Всегда возвращает успешный результат с случайным TransactionId.
/// </summary>
public class FakeExternalPaymentProvider : IExternalPaymentProvider
{
    public Task<ExternalPaymentResponse> ProcessPaymentAsync(ExternalPaymentRequest request)
    {
        var response = new ExternalPaymentResponse
        {
            IsSuccessful = true,
            TxnId = $"TXN-{Guid.NewGuid():N}",
            ChargedAmount = request.Amount,
            CurrencyCode = request.CurrencyCode,
            Timestamp = DateTime.UtcNow
        };
        return Task.FromResult(response);
    }

    public Task<ExternalPaymentResponse> ProcessRefundAsync(
        string transactionId, decimal amount, string currency)
    {
        var response = new ExternalPaymentResponse
        {
            IsSuccessful = true,
            TxnId = $"REFUND-{Guid.NewGuid():N}",
            ChargedAmount = amount,
            CurrencyCode = currency,
            Timestamp = DateTime.UtcNow
        };
        return Task.FromResult(response);
    }
}
