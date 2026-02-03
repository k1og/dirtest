using Microsoft.AspNetCore.Mvc;
using dta1.Contracts;
using dta1.Services;

namespace dta1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService) => _purchaseService = purchaseService;

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PurchaseFromCart([FromBody] PurchaseFromCarRequest dto, CancellationToken ct)
    {
        await _purchaseService.PurchaseFromCartAsync(dto, ct);
        return Ok(new { message = "Purchase completed" });
    }
}
