namespace MyHotel.Application.DTOs;

/// <summary>
/// Результат платёжной операции, возвращаемый IPaymentGateway.
/// </summary>
public class PaymentResultDto
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
    public decimal AmountCharged { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime ProcessedAt { get; set; }

    public static PaymentResultDto Successful(string transactionId, decimal amount, string currency) =>
        new()
        {
            Success = true,
            TransactionId = transactionId,
            AmountCharged = amount,
            Currency = currency,
            ProcessedAt = DateTime.UtcNow
        };

    public static PaymentResultDto Failed(string error) =>
        new()
        {
            Success = false,
            ErrorMessage = error,
            ProcessedAt = DateTime.UtcNow
        };
}
