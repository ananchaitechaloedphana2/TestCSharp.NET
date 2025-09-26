namespace DisasterPredictionApi.Models
{
    public class DisasterRiskReport
    {
        public int RegionId { get; set; }
        public string DisasterType { get; set; } = string.Empty;
        public double RiskScore { get; set; }
        public string RiskLevel { get; set; } = "Low";
        public bool AlertTriggered { get; set; }
    }
}