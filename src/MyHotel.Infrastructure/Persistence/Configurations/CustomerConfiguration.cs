using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.LastName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Phone).HasMaxLength(30);
        builder.Property(c => c.LoyaltyPoints);
        builder.Property(c => c.PreferredNotification)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Связь Customer ↔ User (1:1, optional)
        builder.Property(c => c.UserId);
        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(c => c.UserId).IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");

        // Computed property FullName — не маппится в БД
        builder.Ignore(c => c.FullName);

        builder.HasIndex(c => c.Email).IsUnique();
    }
}
