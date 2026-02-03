using Microsoft.EntityFrameworkCore;
using dta1.Models;

namespace dta1.Repositories;

public interface IStoreRepository
{
    Task<Store> GetStoreAsync(CancellationToken ct = default);
    Task UpdateBalanceAsync(decimal delta, CancellationToken ct = default);
}

public class StoreRepository : IStoreRepository
{
    private readonly AppDbContext _db;

    public StoreRepository(AppDbContext db) => _db = db;

    public async Task<Store> GetStoreAsync(CancellationToken ct = default) =>
        await _db.Stores.FirstAsync(ct);

    public async Task UpdateBalanceAsync(decimal delta, CancellationToken ct = default)
    {
        var store = await _db.Stores.FirstAsync(ct);
        store.Balance += delta;
        await _db.SaveChangesAsync(ct);
    }
}
