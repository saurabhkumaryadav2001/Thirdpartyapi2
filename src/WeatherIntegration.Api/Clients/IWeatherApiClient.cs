using WeatherIntegration.Api.Models;

namespace WeatherIntegration.Api.Clients;

public interface IWeatherApiClient
{
    Task<WeatherResponseDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken);
}
