using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(int productId, int quantity)
    {
        var result = await _orderService.CheckoutAsync(productId, quantity);
        if (!result.Success)
            return BadRequest(result.Message);

        return Ok(result.Message);
    }
}
