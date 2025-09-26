using Microsoft.AspNetCore.Mvc;
using DisasterPredictionApi.Models;
using System.Collections.Generic;

namespace DisasterPredictionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisasterRisksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetRisks()
        {
            var report = new DisasterRiskReport
            {
                RegionId = 1,
                DisasterType = "Flood",
                RiskScore = 70,
                RiskLevel = "High",
                AlertTriggered = true
            };

            return Ok(new List<DisasterRiskReport> { report });
        }
    }
}