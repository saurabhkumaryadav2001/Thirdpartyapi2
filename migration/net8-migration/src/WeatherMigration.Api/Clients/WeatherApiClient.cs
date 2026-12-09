using System.Globalization;
using System.Net.Http.Json;
using WeatherMigration.Api.Models;
namespace WeatherMigration.Api.Clients;
public sealed class WeatherApiClient(HttpClient http, ILogger<WeatherApiClient> logger) : IWeatherApiClient
{
    public async Task<WeatherSummary> GetCurrentAsync(string city, CancellationToken ct)
    {
        var geoUrl = "https://geocoding-api.open-meteo.com/v1/search?name=" + Uri.EscapeDataString(city) + "&count=1&language=en&format=json";
        using var geoResponse = await http.GetAsync(geoUrl, ct);
        if (!geoResponse.IsSuccessStatusCode) throw new HttpRequestException("Geocoding provider failed.", null, geoResponse.StatusCode);
        var geo = await geoResponse.Content.ReadFromJsonAsync<GeoResponse>(cancellationToken: ct);
        var point = geo?.Results?.FirstOrDefault();
        if (point is null) throw new KeyNotFoundException("City was not found.");

        // Reuse the factory-managed handler/pool for all outbound provider calls.
        var forecastUrl = "https://api.open-meteo.com/v1/forecast?latitude="
            + point.Latitude.ToString(CultureInfo.InvariantCulture)
            + "&longitude=" + point.Longitude.ToString(CultureInfo.InvariantCulture)
            + "&current=temperature_2m";
        using var forecastResponse = await http.GetAsync(forecastUrl, ct);
        if (!forecastResponse.IsSuccessStatusCode) throw new HttpRequestException("Forecast provider failed.", null, forecastResponse.StatusCode);
        var forecast = await forecastResponse.Content.ReadFromJsonAsync<ForecastResponse>(cancellationToken: ct);
        if (forecast?.Current is null) throw new InvalidOperationException("Forecast response was incomplete.");
        logger.LogInformation("Fetched current weather for {City}", point.Name);
        return new WeatherSummary(point.Name, forecast.Current.Temperature_2m, "Open-Meteo");
    }
}