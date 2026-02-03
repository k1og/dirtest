using Microsoft.EntityFrameworkCore;
using dta1.Models;

namespace dta1.Repositories;

public interface ICartRepository
{
    Task<CartItem?> GetByCustomerAndProductAsync(string customerId, int productId, CancellationToken ct = default);
    Task<IReadOnlyList<CartItem>> GetByCustomerAsync(string customerId, CancellationToken ct = default);
    Task<CartItem> AddAsync(CartItem item, CancellationToken ct = default);
    Task UpdateAsync(CartItem item, CancellationToken ct = default);
    Task DeleteAsync(CartItem item, CancellationToken ct = default);
}

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;

    public CartRepository(AppDbContext db) => _db = db;

    public async Task<CartItem?> GetByCustomerAndProductAsync(string customerId, int productId, CancellationToken ct = default) =>
        await _db.CartItems
            .Include(c => c.Product!)
            .ThenInclude(p => p.ProductType)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.ProductId == productId, ct);

    public async Task<IReadOnlyList<CartItem>> GetByCustomerAsync(string customerId, CancellationToken ct = default) =>
        await _db.CartItems
            .Include(c => c.Product!)
            .ThenInclude(p => p.ProductType)
            .Where(c => c.CustomerId == customerId)
            .ToListAsync(ct);

    public async Task<CartItem> AddAsync(CartItem item, CancellationToken ct = default)
    {
        _db.CartItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public async Task UpdateAsync(CartItem item, CancellationToken ct = default)
    {
        _db.CartItems.Update(item);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(CartItem item, CancellationToken ct = default)
    {
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync(ct);
    }
}
