using dta1.Contracts;
using dta1.Models;
using dta1.Repositories;
using dta1.Validation;

namespace dta1.Services;

public interface ICartService
{
    Task<CartResponse?> GetCartAsync(string customerId, CancellationToken ct = default);
    Task<bool> AddToCartAsync(CartAddRequest request, CancellationToken ct = default);
    Task<bool> RemoveFromCartAsync(CartRemoveRequest request, CancellationToken ct = default);
}

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IProductRepository _productRepo;
    private readonly ICartValidation _validation;

    public CartService(ICartRepository cartRepo, IProductRepository productRepo, ICartValidation validation)
    {
        _cartRepo = cartRepo;
        _productRepo = productRepo;
        _validation = validation;
    }

    public async Task<CartResponse?> GetCartAsync(string customerId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerId)) return null;
        var items = await _cartRepo.GetByCustomerAsync(customerId, ct);
        return new CartResponse(customerId, items.Select(ToItemDto).ToList());
    }

    public async Task<bool> AddToCartAsync(CartAddRequest request, CancellationToken ct = default)
    {
        var product = await _productRepo.GetByBarcodeAsync(request.Barcode, ct);
        var existing = product != null ? await _cartRepo.GetByCustomerAndProductAsync(request.CustomerId, product.Id, ct) : null;

        var (isValid, error) = _validation.ValidateAdd(request, product, existing);
        if (!isValid) throw new ArgumentException(error);

        if (existing != null)
        {
            existing.Quantity += request.Quantity;
            await _cartRepo.UpdateAsync(existing, ct);
        }
        else
        {
            await _cartRepo.AddAsync(new CartItem
            {
                CustomerId = request.CustomerId,
                ProductId = product!.Id,
                Quantity = request.Quantity
            }, ct);
        }

        return true;
    }

    public async Task<bool> RemoveFromCartAsync(CartRemoveRequest request, CancellationToken ct = default)
    {
        var product = await _productRepo.GetByBarcodeAsync(request.Barcode, ct);
        var item = product != null ? await _cartRepo.GetByCustomerAndProductAsync(request.CustomerId, product.Id, ct) : null;

        var (isValid, error) = _validation.ValidateRemove(request, product, item);
        if (!isValid) throw new ArgumentException(error);

        item!.Quantity -= request.Quantity;
        if (item.Quantity <= 0)
            await _cartRepo.DeleteAsync(item, ct);
        else
            await _cartRepo.UpdateAsync(item, ct);
        return true;
    }

    private static CartItemResponse ToItemDto(CartItem c)
    {
        var p = c.Product!;
        return new CartItemResponse(c.Id, p.Barcode, p.ProductType.Name, p.Size, p.Color, p.Price, c.Quantity);
    }
}
