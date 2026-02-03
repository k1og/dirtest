using Microsoft.EntityFrameworkCore;
using dta1.Models;

namespace dta1.Repositories;

public interface IProductTypeRepository
{
    Task<ProductType?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductType?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyList<ProductType>> GetAllAsync(CancellationToken ct = default);
    Task<ProductType> AddAsync(ProductType productType, CancellationToken ct = default);
    Task UpdateAsync(ProductType productType, CancellationToken ct = default);
    Task DeleteAsync(ProductType productType, CancellationToken ct = default);
}

public class ProductTypeRepository : IProductTypeRepository
{
    private readonly AppDbContext _db;

    public ProductTypeRepository(AppDbContext db) => _db = db;

    public async Task<ProductType?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.ProductTypes.FindAsync([id], ct);

    public async Task<ProductType?> GetByNameAsync(string name, CancellationToken ct = default) =>
        await _db.ProductTypes.FirstOrDefaultAsync(pt => pt.Name == name, ct);

    public async Task<IReadOnlyList<ProductType>> GetAllAsync(CancellationToken ct = default) =>
        await _db.ProductTypes.ToListAsync(ct);

    public async Task<ProductType> AddAsync(ProductType productType, CancellationToken ct = default)
    {
        _db.ProductTypes.Add(productType);
        await _db.SaveChangesAsync(ct);
        return productType;
    }

    public async Task UpdateAsync(ProductType productType, CancellationToken ct = default)
    {
        _db.ProductTypes.Update(productType);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ProductType productType, CancellationToken ct = default)
    {
        _db.ProductTypes.Remove(productType);
        await _db.SaveChangesAsync(ct);
    }
}
