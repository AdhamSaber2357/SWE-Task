using Microsoft.AspNetCore.Mvc;
using SWE_Task.Services.Interfaces;
namespace SWE_Task.Controllers;
[ApiController]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost("/orders")]
    public async Task<IActionResult> Order([FromQuery] string customer, [FromQuery] string item, CancellationToken cancellationToken) =>
        Content(await orderService.PlaceOrderAsync(customer, item, cancellationToken), "text/plain");
}
