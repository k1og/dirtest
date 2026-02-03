using Microsoft.AspNetCore.Mvc;
using dta1.Contracts;
using dta1.Services;

namespace dta1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService) => _cartService = cartService;

    [HttpGet("{customerId}")]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCart(string customerId, CancellationToken ct)
    {
        var cart = await _cartService.GetCartAsync(customerId, ct);
        return cart == null 
            ? NotFound(new ApiErrorResponse { Status = 404, Title = "Not Found", Details = "Cart not found" }) 
            : Ok(cart);
    }

    [HttpPost("add")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Add([FromBody] CartAddRequest request, CancellationToken ct)
    {
        await _cartService.AddToCartAsync(request, ct);
        return Ok(new { message = "Item added to cart" });
    }

    [HttpPost("remove")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Remove([FromBody] CartRemoveRequest request, CancellationToken ct)
    {
        await _cartService.RemoveFromCartAsync(request, ct);
        return Ok(new { message = "Item removed from cart" });
    }
}
