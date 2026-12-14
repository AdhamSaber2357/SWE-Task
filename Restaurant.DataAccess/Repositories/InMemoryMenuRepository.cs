using Restaurant.DataAccess.Interfaces;
namespace Restaurant.DataAccess.Repositories;
public sealed class InMemoryMenuRepository : IMenuRepository
{
    private readonly Dictionary<string, double> _menuPrices = new() { ["pizza"] = 120.0, ["burger"] = 90.0 };
    public double? GetPrice(string item) => _menuPrices.TryGetValue(item, out var price) ? price : null;
}
