using WeatherIntegration.Api.Clients;
using WeatherIntegration.Api.Models;

namespace WeatherIntegration.Api.Services;

public sealed class WeatherService(IWeatherApiClient weatherApiClient)
{
    public async Task<WeatherSummary> GetCurrentWeatherAsync(
        string city,
        CancellationToken cancellationToken)
    {
        var response = await weatherApiClient.GetCurrentWeatherAsync(city, cancellationToken);
        var condition = response.Conditions.FirstOrDefault();

        return new WeatherSummary(
            response.City,
            response.System.Country,
            response.Main.TemperatureCelsius,
            response.Main.FeelsLikeCelsius,
            response.Main.HumidityPercent,
            response.Main.PressureHpa,
            condition?.Main ?? "Unknown",
            condition?.Description ?? "No description available",
            response.Wind.SpeedMetersPerSecond);
    }
}
