using DisasterPredictionApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace DisasterPredictionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalDataController : ControllerBase
    {
        private readonly IExternalDataService _externalDataService;
        private readonly ILogger<ExternalDataController> _logger;

        public ExternalDataController(IExternalDataService externalDataService, ILogger<ExternalDataController> logger)
        {
            _externalDataService = externalDataService;
            _logger = logger;
        }

        [HttpGet("weather")]
                                                                   
        public async Task<IActionResult> GetWeather([FromQuery] double lat = 13.75, [FromQuery] double lon = 100.50)
        {
            var data = await _externalDataService.GetWeatherDataAsync(lat, lon);
            if (data == null)
            {
                return StatusCode(500, new { error = "Weather API failed" });
            }

            return Ok(data);
        }

        [HttpGet("earthquakes")]
        public async Task<IActionResult> GetEarthquakes()
        {
            var data = await _externalDataService.GetEarthquakeDataAsync();
            if (data == null)
            {
                return StatusCode(500, new { error = "Earthquake API failed" });
            }

            return Ok(data);
        }
    }
}
