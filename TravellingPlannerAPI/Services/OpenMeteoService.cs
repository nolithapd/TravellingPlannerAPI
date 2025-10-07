using System.Net.Http;
using System.Text.Json;
using TravellingPlannerAPI.Models;

namespace TravellingPlannerAPI.Services
{
    public class OpenMeteoService
    {
        private readonly HttpClient _http;

        public OpenMeteoService(HttpClient http)
        {
            _http = http;
        }

        // Search for cities
        public async Task<IEnumerable<City>> SearchCitiesAsync(string input)
        {
            var url = $"https://geocoding-api.open-meteo.com/v1/search?name={input}";
            var response = await _http.GetFromJsonAsync<GeocodingResponse>(url);

            if (response?.Results == null) return new List<City>();

            return response.Results.Select(r => new City
            {
                Name = r.Name,
                Country = r.Country,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                Timezone = r.Timezone
            });
        }

        // Fetch weather forecast
        public async Task<Weather?> GetWeatherAsync(double latitude, double longitude, string timezone)
        {
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&hourly=temperature_2m,precipitation&timezone={timezone}";
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Extract hourly data
            var hourly = root.GetProperty("hourly");
            var temperatures = hourly.GetProperty("temperature_2m");
            var precipitations = hourly.GetProperty("precipitation");

            // Get first values
            double temp = temperatures[0].GetDouble();
            double precipitation = precipitations[0].GetDouble();

            // Return simplified weather data (like Node)
            return new Weather
            {
                Temperature = temp,
                Precipitation = precipitation,
                WeatherCode = precipitation > 0 ? "Rainy" : "Clear"
            };
        }
    }
}
