using dta1.Contracts;
using dta1.Models;
using dta1.Repositories;

namespace dta1.Validation;

public interface IProductTypeValidation
{
    (bool IsValid, string? Error) ValidateCreate(ProductTypeCreateRequest request, ProductType? existingByName);
    (bool IsValid, string? Error) ValidateUpdate(ProductTypeCreateRequest request, ProductType? existingByName, int currentId);
}

public class ProductTypeValidation : IProductTypeValidation
{
    public (bool IsValid, string? Error) ValidateCreate(ProductTypeCreateRequest request, ProductType? existingByName)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return (false, "Name is required");

        if (existingByName != null)
            return (false, "Product type with this name already exists");

        return (true, null);
    }

    public (bool IsValid, string? Error) ValidateUpdate(ProductTypeCreateRequest request, ProductType? existingByName, int currentId)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return (false, "Name is required");

        if (existingByName != null && existingByName.Id != currentId)
            return (false, "Product type with this name already exists");

        return (true, null);
    }
}
