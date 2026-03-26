using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace FinStatsBuddyAPI.Services
{
    public class CoinGeckoService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public CoinGeckoService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;

            _httpClient.DefaultRequestHeaders.Add("User-Agent", "FinStatsBuddyApp");
        }

        private string ConvertAssetId(string asset)
        {
            return asset.ToLower() switch
            {
                "btc" => "bitcoin",
                "eth" => "ethereum",
                "sol" => "solana",
                _ => asset.ToLower()
            };
        }

        public async Task<decimal> GetPrice(string asset)
        {
            asset = ConvertAssetId(asset);

            string cacheKey = $"price_{asset}";

            if (_cache.TryGetValue(cacheKey, out decimal cachedPrice))
            {
                return cachedPrice;
            }

            string url = $"https://api.coingecko.com/api/v3/simple/price?ids={asset}&vs_currencies=inr";

            var response = await _httpClient.GetStringAsync(url);

            var json = JsonDocument.Parse(response);

            decimal price = json
                .RootElement
                .GetProperty(asset)
                .GetProperty("inr")
                .GetDecimal();

            _cache.Set(cacheKey, price, TimeSpan.FromSeconds(60));

            return price;
        }

        public async Task<List<object>> GetHistory(string asset)
        {
            asset = ConvertAssetId(asset);

            string cacheKey = $"history_{asset}";

            if (_cache.TryGetValue(cacheKey, out List<object> cachedHistory))
            {
                return cachedHistory;
            }

            string url = $"https://api.coingecko.com/api/v3/coins/{asset}/market_chart?vs_currency=inr&days=7";

            var response = await _httpClient.GetStringAsync(url);

            var json = JsonDocument.Parse(response);

            var prices = json.RootElement.GetProperty("prices");

            var result = new List<object>();

            foreach (var item in prices.EnumerateArray())
            {
                long timestamp = item[0].GetInt64();
                decimal price = item[1].GetDecimal();

                result.Add(new
                {
                    timestamp = timestamp,
                    price = price
                });
            }

            _cache.Set(cacheKey, result, TimeSpan.FromSeconds(60));

            return result;
        }
    }
}