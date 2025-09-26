using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisasterPredictionApi.Services
{
    public class ExternalDataService : IExternalDataService
    {
        private readonly HttpClient _httpClient;
        private readonly IDistributedCache _cache;
        private readonly ILogger<ExternalDataService> _logger;

        private readonly string _openWeatherApiKey;

        public ExternalDataService(
            IHttpClientFactory httpClientFactory,
            IDistributedCache cache,
            ILogger<ExternalDataService> logger,
            IConfiguration config)
        {
            _httpClient = httpClientFactory.CreateClient();
            _cache = cache;
            _logger = logger;
            _openWeatherApiKey = config["OpenWeatherMap:ApiKey"];
        }

        public async Task<JsonDocument?> GetWeatherDataAsync(double lat, double lon)
        {
            string cacheKey = $"weather_{lat}_{lon}";
            var cached = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cached))
            {
                _logger.LogInformation("✅ Weather data loaded from cache.");
                return JsonDocument.Parse(cached);
            }

            var url = $"https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&exclude=hourly,daily&appid={_openWeatherApiKey}";
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                await _cache.SetStringAsync(cacheKey, response, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
                });

                _logger.LogInformation("🌍 Weather data fetched from OpenWeather API.");
                return JsonDocument.Parse(response);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError("❌ Failed to fetch weather data: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<JsonDocument?> GetEarthquakeDataAsync()
        {
            string cacheKey = "earthquake_today";
            var cached = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cached))
            {
                _logger.LogInformation("Earthquake data loaded from cache.");
                return JsonDocument.Parse(cached);
            }

            var url = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                await _cache.SetStringAsync(cacheKey, response, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
                });

                _logger.LogInformation("Earthquake data fetched from USGS API.");
                return JsonDocument.Parse(response);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError("Failed to fetch earthquake data: {Message}", ex.Message);
                return null;
            }
        }
    }
}
