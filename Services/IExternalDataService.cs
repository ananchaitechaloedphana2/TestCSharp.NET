using System.Threading.Tasks;
using System.Text.Json;

namespace DisasterPredictionApi.Services
{
    public interface IExternalDataService
    {
        Task<JsonDocument?> GetWeatherDataAsync(double lat, double lon);
        Task<JsonDocument?> GetEarthquakeDataAsync();
    }
}
