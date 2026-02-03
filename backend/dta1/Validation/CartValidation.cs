using dta1.Contracts;
using dta1.Models;

namespace dta1.Validation;

public interface ICartValidation
{
    (bool IsValid, string? Error) ValidateAdd(CartAddRequest request, Product? product, CartItem? existingCartItem);
    (bool IsValid, string? Error) ValidateRemove(CartRemoveRequest request, Product? product, CartItem? cartItem);
}

public class CartValidation : ICartValidation
{
    public (bool IsValid, string? Error) ValidateAdd(CartAddRequest request, Product? product, CartItem? existingCartItem)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
            return (false, "CustomerId is required");
        if (string.IsNullOrWhiteSpace(request.Barcode))
            return (false, "Barcode is required");
        if (request.Quantity <= 0)
            return (false, "Quantity must be positive");
        if (product == null)
            return (false, "Product not found");
        if (product.Quantity < request.Quantity)
            return (false, $"Insufficient stock. Available: {product.Quantity}");

        if (existingCartItem != null)
        {
            var newQty = existingCartItem.Quantity + request.Quantity;
            if (product.Quantity < newQty)
                return (false, $"Insufficient stock. Available: {product.Quantity}, already in cart: {existingCartItem.Quantity}");
        }

        return (true, null);
    }

    public (bool IsValid, string? Error) ValidateRemove(CartRemoveRequest request, Product? product, CartItem? cartItem)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
            return (false, "CustomerId is required");
        if (string.IsNullOrWhiteSpace(request.Barcode))
            return (false, "Barcode is required");
        if (product == null)
            return (false, "Product not found");
        if (cartItem == null)
            return (false, "Item not in cart");
        if (request.Quantity <= 0)
            return (false, "Quantity must be positive");
        return (true, null);
    }
}
