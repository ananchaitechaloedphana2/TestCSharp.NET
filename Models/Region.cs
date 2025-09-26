using System.Collections.Generic;

namespace DisasterPredictionApi.Models
{
    public class Region
    {
        public string RegionId { get; set; }
        public LocationCoordinates LocationCoordinates { get; set; }
        public List<string> DisasterTypes { get; set; } = new List<string>();
    }

    public class LocationCoordinates
    {
        public double latitude { get; set; }
        public double longtitude { get; set; }
    }
}
