using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LegacyWeatherApi
{
    // Deliberately shows a legacy pattern: creating HttpClient for every call.
    public sealed class WeatherClient
    {
        public async Task<WeatherResult> GetCurrentAsync(string city)
        {
            using (var client = new HttpClient())
            {
                var geoUrl = "https://geocoding-api.open-meteo.com/v1/search?name="
                    + Uri.EscapeDataString(city) + "&count=1&language=en&format=json";
                var geoJson = await client.GetStringAsync(geoUrl);
                var geo = JsonConvert.DeserializeObject<GeocodingResult>(geoJson);
                if (geo == null || geo.Results == null || geo.Results.Length == 0)
                    throw new InvalidOperationException("City not found");
                var point = geo.Results[0];
                var url = "https://api.open-meteo.com/v1/forecast?latitude=" + point.Latitude
                    + "&longitude=" + point.Longitude + "&current=temperature_2m";
                var json = await client.GetStringAsync(url);
                var forecast = JsonConvert.DeserializeObject<ForecastResult>(json);
                return new WeatherResult { City = point.Name, TemperatureCelsius = forecast.Current.Temperature };
            }
        }
    }
    public sealed class GeocodingResult { public GeoPoint[] Results { get; set; } }
    public sealed class GeoPoint { public string Name { get; set; } public double Latitude { get; set; } public double Longitude { get; set; } }
    public sealed class ForecastResult { public CurrentWeather Current { get; set; } }
    public sealed class CurrentWeather { public double Temperature { get; set; } }
}