using dta1.Models;

namespace dta1.Validation;

public interface IPurchaseValidation
{
    (bool IsValid, string? Error) ValidateCartCheckout(IReadOnlyList<CartItem> cartItems);
}

public class PurchaseValidation : IPurchaseValidation
{
    public (bool IsValid, string? Error) ValidateCartCheckout(IReadOnlyList<CartItem> cartItems)
    {
        if (cartItems.Count == 0)
            return (false, "Cart is empty");

        foreach (var item in cartItems)
        {
            if (item.Product == null)
                return (false, $"Product not found for cart item (ProductId: {item.ProductId})");
            if (item.Quantity <= 0)
                return (false, "Cart item quantity must be positive");
            if (item.Product.Quantity < item.Quantity)
                return (false, $"Insufficient stock for {item.Product.Barcode}. Available: {item.Product.Quantity}, requested: {item.Quantity}");
        }

        return (true, null);
    }
}
