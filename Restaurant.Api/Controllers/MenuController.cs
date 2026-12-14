using Microsoft.AspNetCore.Mvc;
using Restaurant.Services.Interfaces;
namespace Restaurant.Api.Controllers;
[ApiController]
public sealed class MenuController(IMenuService menuService) : ControllerBase
{
    [HttpGet("/menu/price")]
    public IActionResult Price([FromQuery] string item)
    {
        var price = menuService.GetPrice(item);
        return price.HasValue ? Ok(price.Value) : Content("null", "application/json");
    }
}
