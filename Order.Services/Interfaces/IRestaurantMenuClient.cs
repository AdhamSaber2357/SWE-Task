namespace SWE_Task.Services.Interfaces;
public interface IRestaurantMenuClient { Task<double?> GetPriceAsync(string item, CancellationToken cancellationToken = default); }
