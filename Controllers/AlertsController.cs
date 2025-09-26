using Microsoft.AspNetCore.Mvc;
using DisasterPredictionApi.Models;
using DisasterPredictionApi.Services;
using System.Collections.Generic;
using System;

namespace DisasterPredictionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private static List<Alert> alerts = new();
        private readonly IAlertService _alertService;

        public AlertsController(IAlertService alertService)
        {
            _alertService = alertService;
        }

        [HttpPost("send")]
        public IActionResult SendAlert([FromBody] Alert alert)
        {
            alert.Id = alerts.Count + 1;
            alert.Timestamp = DateTime.UtcNow;
            alerts.Add(alert);
            if (!string.IsNullOrEmpty(alert.PhoneNumber))
            {
                _alertService.SendSms(alert.PhoneNumber, alert.AlertMessage);
            }

            if (!string.IsNullOrEmpty(alert.Email))
            {
                _alertService.SendEmail(alert.Email, "Disaster Alert", alert.AlertMessage);
            }

            Console.WriteLine($"[AlertMessage]== {alert.AlertMessage}");
            return Ok(alert);
        }

        [HttpGet]
        public IActionResult GetAlerts() => Ok(alerts);
    }
}
