namespace MyHotel.Infrastructure.ExternalServices;

/// <summary>
/// Модель внешнего платёжного сервиса (условный Stripe-like API).
/// Работает с примитивными типами — никаких доменных объектов.
/// </summary>
public interface IExternalPaymentProvider
{
    /// <summary>Списать средства.</summary>
    Task<ExternalPaymentResponse> ProcessPaymentAsync(ExternalPaymentRequest request);

    /// <summary>Вернуть средства.</summary>
    Task<ExternalPaymentResponse> ProcessRefundAsync(string transactionId, decimal amount, string currency);
}

public class ExternalPaymentRequest
{
    public string OrderReference { get; set; } = null!;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string PaymentType { get; set; } = null!; // "credit_card", "debit_card", etc.
    public string? Description { get; set; }
}

public class ExternalPaymentResponse
{
    public bool IsSuccessful { get; set; }
    public string? TxnId { get; set; }
    public string? Error { get; set; }
    public decimal ChargedAmount { get; set; }
    public string? CurrencyCode { get; set; }
    public DateTime Timestamp { get; set; }
}
