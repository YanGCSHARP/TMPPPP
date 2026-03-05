using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(b => b.CustomerId);
        builder.Property(b => b.RoomId);
        builder.Property(b => b.NumberOfGuests);
        builder.Property(b => b.DiscountPercent).HasColumnType("decimal(5,2)");
        builder.Property(b => b.CreatedAt);
        builder.Property(b => b.ModifiedAt);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(b => b.Type)
            .HasConversion<string>()
            .HasMaxLength(30);

        // Value Object: DateRange → owned type
        builder.OwnsOne(b => b.Dates, dates =>
        {
            dates.Property(d => d.CheckIn)
                .HasColumnName("CheckIn")
                .HasColumnType("date");
            dates.Property(d => d.CheckOut)
                .HasColumnName("CheckOut")
                .HasColumnType("date");
            // Computed property Nights — не маппится
            dates.Ignore(d => d.Nights);
        });

        // Value Object: Money → owned type
        builder.OwnsOne(b => b.TotalPrice, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("TotalPrice_Amount")
                .HasColumnType("decimal(18,2)");
            money.Property(m => m.Currency)
                .HasColumnName("TotalPrice_Currency")
                .HasMaxLength(3);
        });

        // Extras: List<string> → JSON column
        builder.Property<List<string>>("_extras")
            .HasColumnName("Extras")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new())
            .HasColumnType("jsonb")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // SpecialRequests: List<string> → JSON column
        builder.Property<List<string>>("_specialRequests")
            .HasColumnName("SpecialRequests")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new())
            .HasColumnType("jsonb")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Навигация
        builder.HasOne(b => b.Customer)
            .WithMany()
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Room)
            .WithMany()
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // Игнорируем поведенческие/runtime свойства
        builder.Ignore(b => b.RoomComponent);
        builder.Ignore(b => b.CurrentState);
        builder.Ignore(b => b.DomainEvents);

        // Индексы
        builder.HasIndex(b => b.CustomerId);
        builder.HasIndex(b => b.RoomId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.CreatedAt);
    }
}
