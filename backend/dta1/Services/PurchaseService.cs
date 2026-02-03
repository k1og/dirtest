using Microsoft.EntityFrameworkCore;
using dta1.Contracts;
using dta1.Repositories;
using dta1.Validation;

namespace dta1.Services;

public interface IPurchaseService
{
    Task<bool> PurchaseFromCartAsync(PurchaseFromCarRequest dto, CancellationToken ct = default);
}

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;
    private readonly ICartRepository _cartRepo;
    private readonly IProductRepository _productRepo;
    private readonly IStoreRepository _storeRepo;
    private readonly IPurchaseValidation _validation;

    public PurchaseService(
        AppDbContext db,
        ICartRepository cartRepo,
        IProductRepository productRepo,
        IStoreRepository storeRepo,
        IPurchaseValidation validation)
    {
        _db = db;
        _cartRepo = cartRepo;
        _productRepo = productRepo;
        _storeRepo = storeRepo;
        _validation = validation;
    }

    public async Task<bool> PurchaseFromCartAsync(PurchaseFromCarRequest dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerId))
            throw new ArgumentException("CustomerId is required");

        var cartItems = await _cartRepo.GetByCustomerAsync(dto.CustomerId, ct);
        var (isValid, error) = _validation.ValidateCartCheckout(cartItems);
        if (!isValid) throw new ArgumentException(error);

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            decimal totalAmount = 0;

            // todo: update in bulk
            foreach (var item in cartItems)
            {
                var product = item.Product!;
                product.Quantity -= item.Quantity;
                totalAmount += product.Price * item.Quantity;
                await _productRepo.UpdateAsync(product, ct);
            }

            await _storeRepo.UpdateBalanceAsync(totalAmount, ct);

            // todo: update in bulk
            foreach (var item in cartItems)
                await _cartRepo.DeleteAsync(item, ct);

            await transaction.CommitAsync(ct);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
