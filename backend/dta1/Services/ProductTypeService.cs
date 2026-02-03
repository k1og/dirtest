using dta1.Contracts;
using dta1.Models;
using dta1.Repositories;
using dta1.Validation;

namespace dta1.Services;

public interface IProductTypeService
{
    Task<ProductTypeResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductTypeResponse?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyList<ProductTypeResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ProductTypeResponse> CreateAsync(ProductTypeCreateRequest request, CancellationToken ct = default);
    Task<ProductTypeResponse?> UpdateAsync(int id, ProductTypeCreateRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public class ProductTypeService : IProductTypeService
{
    private readonly IProductTypeRepository _productTypeRepo;
    private readonly IProductTypeValidation _validation;

    public ProductTypeService(IProductTypeRepository productTypeRepo, IProductTypeValidation validation)
    {
        _productTypeRepo = productTypeRepo;
        _validation = validation;
    }

    public async Task<ProductTypeResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var pt = await _productTypeRepo.GetByIdAsync(id, ct);
        return pt == null ? null : ToDto(pt);
    }

    public async Task<ProductTypeResponse?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        var pt = await _productTypeRepo.GetByNameAsync(name, ct);
        return pt == null ? null : ToDto(pt);
    }

    public async Task<IReadOnlyList<ProductTypeResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _productTypeRepo.GetAllAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ProductTypeResponse> CreateAsync(ProductTypeCreateRequest request, CancellationToken ct = default)
    {
        var existing = await _productTypeRepo.GetByNameAsync(request.Name, ct);
        var (isValid, error) = _validation.ValidateCreate(request, existing);
        if (!isValid) throw new ArgumentException(error);

        var productType = new ProductType
        {
            Name = request.Name
        };
        var added = await _productTypeRepo.AddAsync(productType, ct);
        return ToDto(added);
    }

    public async Task<ProductTypeResponse?> UpdateAsync(int id, ProductTypeCreateRequest request, CancellationToken ct = default)
    {
        var pt = await _productTypeRepo.GetByIdAsync(id, ct);
        if (pt == null) return null;

        var existing = await _productTypeRepo.GetByNameAsync(request.Name, ct);
        var (isValid, error) = _validation.ValidateUpdate(request, existing, id);
        if (!isValid) throw new ArgumentException(error);

        pt.Name = request.Name;
        await _productTypeRepo.UpdateAsync(pt, ct);
        return ToDto(pt);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var pt = await _productTypeRepo.GetByIdAsync(id, ct);
        if (pt == null) return false;
        await _productTypeRepo.DeleteAsync(pt, ct);
        return true;
    }

    private static ProductTypeResponse ToDto(ProductType pt) =>
        new(pt.Id, pt.Name);
}
