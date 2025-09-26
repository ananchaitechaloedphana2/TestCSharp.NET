namespace DisasterPredictionApi.Models
{
    public class AlertSetting
    {
        public int Id { get; set; }
        public int RegionId { get; set; }
        public string DisasterType { get; set; } = string.Empty;
        public double ThresholdScore { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}