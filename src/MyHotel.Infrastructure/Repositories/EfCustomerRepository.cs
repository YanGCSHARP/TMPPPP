using Microsoft.EntityFrameworkCore;
using MyHotel.Domain.Entities;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Persistence;

namespace MyHotel.Infrastructure.Repositories;

public class EfCustomerRepository : ICustomerRepository
{
    private readonly MyHotelDbContext _db;

    public EfCustomerRepository(MyHotelDbContext db) =>
        _db = db ?? throw new ArgumentNullException(nameof(db));

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await _db.Customers
            .FirstOrDefaultAsync(c => c.Email == email, ct);

    public async Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Customers.OrderBy(c => c.LastName).ToListAsync(ct);

    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        await _db.Customers.AddAsync(customer, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        _db.Customers.Update(customer);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _db.Customers.FindAsync(new object[] { id }, ct);
        if (customer is not null)
        {
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync(ct);
        }
    }
}
