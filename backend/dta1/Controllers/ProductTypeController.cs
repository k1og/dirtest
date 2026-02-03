using Microsoft.AspNetCore.Mvc;
using dta1.Contracts;
using dta1.Services;

namespace dta1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
public class ProductTypeController : ControllerBase
{
    private readonly IProductTypeService _productTypeService;

    public ProductTypeController(IProductTypeService productTypeService) => _productTypeService = productTypeService;

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var productType = await _productTypeService.GetByIdAsync(id, ct);
        return productType == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product type not found" }) 
            : Ok(productType);
    }

    [HttpGet("name/{name}")]
    [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByName(string name, CancellationToken ct)
    {
        var productType = await _productTypeService.GetByNameAsync(name, ct);
        return productType == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product type not found" }) 
            : Ok(productType);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _productTypeService.GetAllAsync(ct));

    [HttpPost]
    [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ProductTypeCreateRequest request, CancellationToken ct)
    {
        var productType = await _productTypeService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = productType.Id }, productType);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] ProductTypeCreateRequest request, CancellationToken ct)
    {
        var productType = await _productTypeService.UpdateAsync(id, request, ct);
        return productType == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product type not found" }) 
            : Ok(productType);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _productTypeService.DeleteAsync(id, ct);
        return deleted 
            ? Ok(new { message = "Product type deleted successfully" }) 
            : NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Product type not found" });
    }
}
