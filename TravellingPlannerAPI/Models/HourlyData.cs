using System.Text.Json.Serialization;

namespace TravellingPlannerAPI.Models
{
    public class HourlyData
    {
        [JsonPropertyName("temperature_2m")]
        public List<double>? Temperature2m { get; set; }

        [JsonPropertyName("precipitation")]
        public List<double>? Precipitation { get; set; }

        [JsonPropertyName("windspeed_10m")]
        public List<double>? Windspeed10m { get; set; }
    }
}
