using System;

namespace DisasterPredictionApi.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public int RegionId { get; set; }
        public string DisasterType { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = "Low";
        public string AlertMessage { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}