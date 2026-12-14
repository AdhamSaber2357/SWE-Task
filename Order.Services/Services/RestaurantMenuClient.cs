using System.Collections.Concurrent;
using System.Net.Http.Json;
using SWE_Task.Services.Interfaces;

namespace SWE_Task.Services.Services;

public sealed class RestaurantMenuClient(HttpClient httpClient) : IRestaurantMenuClient
{
    private static readonly ConcurrentDictionary<string, CachedPrice> PriceCache = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);

    public async Task<double?> GetPriceAsync(string item, CancellationToken cancellationToken = default)
    {
        if (PriceCache.TryGetValue(item, out var cached) && cached.ExpiresAt > DateTimeOffset.UtcNow)
            return cached.Price;

        var price = await httpClient.GetFromJsonAsync<double?>(
            $"menu/price?item={Uri.EscapeDataString(item)}",
            cancellationToken);

        PriceCache[item] = new CachedPrice(price, DateTimeOffset.UtcNow.Add(CacheDuration));
        return price;
    }

    private sealed record CachedPrice(double? Price, DateTimeOffset ExpiresAt);
}
