using System.ComponentModel.DataAnnotations;
using dta1.Contracts;
using dta1.Models;
using dta1.Repositories;
using dta1.Validation;

namespace dta1.Services;

public interface IProductService
{
    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductResponse?> GetByBarcodeAsync(string barcode, CancellationToken ct = default);
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(ProductCreateRequest request, CancellationToken ct = default);
    Task<ProductResponse?> UpdateAsync(int id, ProductCreateRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<StockReportDto> GetStockReportAsync(string? type, string? size, CancellationToken ct = default);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly IProductTypeRepository _productTypeRepo;
    private readonly IProductValidation _validation;

    public ProductService(IProductRepository productRepo, IProductTypeRepository productTypeRepo, IProductValidation validation)
    {
        _productRepo = productRepo;
        _productTypeRepo = productTypeRepo;
        _validation = validation;
    }

    public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var p = await _productRepo.GetByIdAsync(id, ct);
        return p == null ? null : ToDto(p);
    }

    public async Task<ProductResponse?> GetByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        var p = await _productRepo.GetByBarcodeAsync(barcode, ct);
        return p == null ? null : ToDto(p);
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _productRepo.GetAllAsync(ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ProductResponse> CreateAsync(ProductCreateRequest request, CancellationToken ct = default)
    {
        var (isValid, error) = _validation.ValidateCreateAsync(request, ct);
        if (!isValid) throw new ArgumentException(error);

        var productType = await _productTypeRepo.GetByIdAsync(request.ProductTypeId, ct);
        if (productType == null)
            throw new ArgumentException("Product type not found");

        var product = new Product
        {
            Barcode = request.Barcode,
            Price = request.Price,
            Color = request.Color,
            Size = request.Size,
            ProductTypeId = request.ProductTypeId,
            Quantity = request.Quantity
        };
        var added = await _productRepo.AddAsync(product, ct);
        added.ProductType = productType;
        return ToDto(added);
    }

    public async Task<ProductResponse?> UpdateAsync(int id, ProductCreateRequest request, CancellationToken ct = default)
    {
        var p = await _productRepo.GetByIdAsync(id, ct);
        if (p == null) return null;
        var (isValid, error) = _validation.ValidateCreateAsync(request, ct);
        if (!isValid) throw new ArgumentException(error);

        var productType = await _productTypeRepo.GetByIdAsync(request.ProductTypeId, ct);
        if (productType == null)
            throw new ArgumentException("Product type not found");
        
        p.Barcode = request.Barcode;
        p.Price = request.Price;
        p.Color = request.Color;
        p.Size = request.Size;
        p.ProductTypeId = request.ProductTypeId;
        p.Quantity = request.Quantity;
        
        await _productRepo.UpdateAsync(p, ct);
        p.ProductType = productType;
        return ToDto(p);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var p = await _productRepo.GetByIdAsync(id, ct);
        if (p == null) return false;
        await _productRepo.DeleteAsync(p, ct);
        return true;
    }

    public async Task<StockReportDto> GetStockReportAsync(string? type, string? size, CancellationToken ct = default)
    {
        var items = await _productRepo.GetByFiltersAsync(type, size, ct);
        return new StockReportDto(items.Select(p => new StockReportItemDto(
            p.Id, p.Barcode, p.ProductType.Name, p.Size, p.Color, p.Price, p.Quantity)).ToList());
    }

    private static ProductResponse ToDto(Product p) =>
        new(p.Id, p.Barcode, p.Price, p.Color, p.Size, p.ProductTypeId, p.ProductType.Name, p.Quantity);
}
