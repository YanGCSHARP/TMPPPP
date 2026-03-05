using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.HotelId);
        builder.Property(r => r.CustomerId);
        builder.Property(r => r.Rating);
        builder.Property(r => r.Comment).HasMaxLength(2000);
        builder.Property(r => r.CreatedAt);

        builder.HasOne(r => r.Hotel)
            .WithMany()
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.HotelId);
        builder.HasIndex(r => r.CustomerId);
        builder.HasIndex(r => new { r.HotelId, r.CustomerId }).IsUnique();
    }
}
