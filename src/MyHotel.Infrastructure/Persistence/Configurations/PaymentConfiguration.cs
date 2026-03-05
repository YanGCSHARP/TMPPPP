using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.BookingId);
        builder.Property(p => p.TransactionDate);
        builder.Property(p => p.ExternalTransactionId).HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(500);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(p => p.Method)
            .HasConversion<string>()
            .HasMaxLength(30);

        // Value Object: Money → owned type
        builder.OwnsOne(p => p.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("Amount")
                .HasColumnType("decimal(18,2)");
            money.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3);
        });

        builder.HasIndex(p => p.BookingId);
        builder.HasIndex(p => p.Status);
    }
}
