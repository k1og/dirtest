using Microsoft.AspNetCore.Mvc;
using dta1.Contracts;
using dta1.Services;

namespace dta1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService) => _productService = productService;

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var product = await _productService.GetByIdAsync(id, ct);
        return product == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product not found" }) 
            : Ok(product);
    }

    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByBarcode(string barcode, CancellationToken ct)
    {
        var product = await _productService.GetByBarcodeAsync(barcode, ct);
        return product == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product not found" }) 
            : Ok(product);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _productService.GetAllAsync(ct));

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ProductCreateRequest request, CancellationToken ct)
    {
        var product = await _productService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateQuantity(int id, [FromBody] ProductCreateRequest request, CancellationToken ct)
    {
        var product = await _productService.UpdateAsync(id, request, ct);
        return product == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product not found" }) 
            : Ok(product);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _productService.DeleteAsync(id, ct);
        return deleted 
            ? Ok(new { message = "Product deleted successfully" }) 
            : NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product not found" });
    }

    [HttpGet("report/stock")]
    [ProducesResponseType(typeof(StockReportDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> StockReport(
        [FromQuery] string? type,
        [FromQuery] string? size,
        CancellationToken ct) =>
        Ok(await _productService.GetStockReportAsync(type, size, ct));
}
