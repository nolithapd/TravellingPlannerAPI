using TravellingPlannerAPI.Models;
using TravellingPlannerAPI.Services;

namespace TravellingPlannerAPI.GraphQL
{
    public class Query
    {
        private readonly OpenMeteoService _service;

        public Query(OpenMeteoService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<City>> SearchCities(string input)
            => await _service.SearchCitiesAsync(input);

        public async Task<Weather?> GetWeather(double latitude, double longitude, string timezone)
            => await _service.GetWeatherAsync(latitude, longitude, timezone);

        // Simple activity ranking based on weather
        public async Task<IEnumerable<ActivityRanking>> PlanForCity(double latitude, double longitude, string timezone)
        {
            var weather = await _service.GetWeatherAsync(latitude, longitude, timezone);
            if (weather == null) return new List<ActivityRanking>();

            var rankings = new List<ActivityRanking>
            {
                new() { Activity = "Skiing", Score = weather.Temperature < 0 ? 1 : 0 },
                new() { Activity = "Surfing", Score = weather.Temperature > 20 && weather.WindSpeed > 5 ? 0.9 : 0.2 },
                new() { Activity = "Indoor Sightseeing", Score = weather.Precipitation > 2 ? 0.9 : 0.3 },
                new() { Activity = "Outdoor Sightseeing", Score = weather.Precipitation < 1 && weather.Temperature > 10 ? 1 : 0.2 }
            };

            return rankings.OrderByDescending(r => r.Score);
        }
    }
}
