using Microsoft.AspNetCore.Mvc;
using DisasterPredictionApi.Models;
using System.Collections.Generic;

namespace DisasterPredictionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegionsController : ControllerBase
    {
        private static List<Region> regions = new();

        [HttpPost]
        public IActionResult AddRegion([FromBody] Region region)
        {
            if (string.IsNullOrEmpty(region.RegionId))
            {
                region.RegionId = "R"+(regions.Count + 1);
            }
           
            regions.Add(region);
            return Ok(region);
        }

        [HttpGet]
        public IActionResult GetRegions() => Ok(regions);
    }
}