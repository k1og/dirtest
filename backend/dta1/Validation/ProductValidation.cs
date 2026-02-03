using dta1.Contracts;
using dta1.Enums;
using dta1.Models;

namespace dta1.Validation;

public interface IProductValidation
{
    (bool IsValid, string? Error) ValidateCreateAsync(ProductCreateRequest dto, CancellationToken ct = default);

}

public class ProductValidation : IProductValidation
{
    public (bool IsValid, string? Error) ValidateCreateAsync(ProductCreateRequest dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Barcode))
            return (false, "Barcode is required");
        if (dto.Price <= 0)
            return (false, "Price must be positive");
        if (dto.ProductTypeId <= 0)
            return (false, "ProductTypeId is required");
        if (dto.Quantity < 0)
            return (false, "Quantity must be non-negative");
        if (!Enum.TryParse<ProductSize>(dto.Size, out ProductSize size))
            return (false, "Invalid size");
        return (true, null);
    }
}
