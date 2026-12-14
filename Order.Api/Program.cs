using SWE_Task.DataAccess.Interfaces;
using SWE_Task.DataAccess.Repositories;
using SWE_Task.Services.Interfaces;
using SWE_Task.Services.Services;
namespace SWE_Task;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddHttpClient<IRestaurantMenuClient, RestaurantMenuClient>(client =>
        {
            var baseUrl = builder.Configuration["RestaurantService:BaseUrl"] ?? throw new InvalidOperationException("RestaurantService:BaseUrl is not configured.");
            client.BaseAddress = new Uri(baseUrl);
        });
        var app = builder.Build();
        if (app.Environment.IsDevelopment()) app.MapOpenApi();
        app.MapControllers();
        app.Run();
    }
}
