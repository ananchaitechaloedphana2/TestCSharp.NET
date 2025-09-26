using Microsoft.AspNetCore.Mvc;
using DisasterPredictionApi.Models;
using DisasterPredictionApi.Services;
using System.Collections.Generic;
using System;

namespace DisasterPredictionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertSettingsController : ControllerBase
    {
        private static List<AlertSetting> settings = new();
        private readonly IAlertService _alertService;

        public AlertSettingsController(IAlertService alertService)
        {
            _alertService = alertService;
        }

        [HttpPost]
        public IActionResult AddAlertSetting([FromBody] AlertSetting setting)
        {
            setting.Id = settings.Count + 1;

            // ถ้าเกิน threshold ให้ trigger Alert
            if (setting.ThresholdScore >= 80)
            {
                var alertMessage = $"Disaster Alert! Threshold {setting.ThresholdScore} exceeded.";

                var alert = new Alert
                {
                    Id = setting.Id,
                    AlertMessage = alertMessage,
                    Timestamp = DateTime.UtcNow,
                    PhoneNumber = setting.PhoneNumber,
                    Email = setting.Email
                };

                // ส่ง alert
                if (!string.IsNullOrEmpty(alert.PhoneNumber))
                {
                    _alertService.SendSms(alert.PhoneNumber, alert.AlertMessage);
                }

                if (!string.IsNullOrEmpty(alert.Email))
                {
                    _alertService.SendEmail(alert.Email, "Disaster Alert", alert.AlertMessage);
                }

                Console.WriteLine($"[AlertMessage === ] {alert.AlertMessage}");
            }

            settings.Add(setting);
            return Ok(setting);
        }

        [HttpGet]
        public IActionResult GetAlertSettings() => Ok(settings);
    }
}
