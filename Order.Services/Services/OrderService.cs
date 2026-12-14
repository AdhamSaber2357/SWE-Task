using System.Globalization;
using SWE_Task.DataAccess.Interfaces;
using SWE_Task.Services.Interfaces;
namespace SWE_Task.Services.Services;
public sealed class OrderService(IRestaurantMenuClient restaurantMenuClient, IOrderRepository orderRepository) : IOrderService
{
    public async Task<string> PlaceOrderAsync(string customer, string item, CancellationToken cancellationToken = default)
    {
        var price = await restaurantMenuClient.GetPriceAsync(item, cancellationToken);
        if (price is null) return "Error: not on the menu";
        orderRepository.Add(customer, item);
        return $"Order for {item} costs {price.Value.ToString(CultureInfo.InvariantCulture)} EGP";
    }
}
