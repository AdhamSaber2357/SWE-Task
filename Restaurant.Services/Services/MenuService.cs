using Restaurant.DataAccess.Interfaces;
using Restaurant.Services.Interfaces;
namespace Restaurant.Services.Services;
public sealed class MenuService(IMenuRepository menuRepository) : IMenuService
{
    public double? GetPrice(string item) => menuRepository.GetPrice(item);
}
