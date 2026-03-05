using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;

namespace MyHotel.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext для Hotel Reservation System.
/// Конфигурация сущностей — через отдельные IEntityTypeConfiguration-классы.
/// </summary>
public class MyHotelDbContext : DbContext
{
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Review> Reviews => Set<Review>();

    public MyHotelDbContext(DbContextOptions<MyHotelDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Применяем все IEntityTypeConfiguration из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyHotelDbContext).Assembly);
    }
}
