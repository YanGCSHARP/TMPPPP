using MyHotel.Domain.Enums;
using MyHotel.Domain.ValueObjects;

namespace MyHotel.Domain.Entities;

public class Payment : EntityBase
{
    public Guid BookingId { get; private set; }
    public Money Amount { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public PaymentMethod Method { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public string? ExternalTransactionId { get; private set; }
    public string? Description { get; private set; }

    private Payment() : base() { }

    public Payment(Guid bookingId, Money amount, PaymentMethod method,
                   string? description = null)
    {
        BookingId = bookingId;
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        Method = method;
        Status = PaymentStatus.Pending;
        TransactionDate = DateTime.UtcNow;
        Description = description;
    }

    public void MarkCompleted(string externalTransactionId)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException(
                $"Cannot complete payment in status {Status}.");
        Status = PaymentStatus.Completed;
        ExternalTransactionId = externalTransactionId;
    }

    public void MarkFailed()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException(
                $"Cannot fail payment in status {Status}.");
        Status = PaymentStatus.Failed;
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Completed)
            throw new InvalidOperationException(
                "Can only refund completed payments.");
        Status = PaymentStatus.Refunded;
    }
}
