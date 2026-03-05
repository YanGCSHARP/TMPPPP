using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.HotelId);
        builder.Property(r => r.RoomNumber).IsRequired().HasMaxLength(20);
        builder.Property(r => r.Floor);
        builder.Property(r => r.Category).HasConversion<string>().HasMaxLength(50);
        builder.Property(r => r.Description).HasMaxLength(1000);
        builder.Property(r => r.MaxOccupancy);
        builder.Property(r => r.IsAvailable);

        // Value Object: Money → owned type
        builder.OwnsOne(r => r.BasePrice, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("BasePrice_Amount")
                .HasColumnType("decimal(18,2)");
            money.Property(m => m.Currency)
                .HasColumnName("BasePrice_Currency")
                .HasMaxLength(3);
        });

        // Amenities: List<string> → JSON column
        builder.Property<List<string>>("_amenities")
            .HasColumnName("Amenities")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new())
            .HasColumnType("jsonb")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(r => new { r.HotelId, r.RoomNumber }).IsUnique();
    }
}
