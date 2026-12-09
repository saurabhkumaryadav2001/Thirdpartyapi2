using WeatherMigration.Api.Models;
namespace WeatherMigration.Api.Clients;
public interface IWeatherApiClient
{
    Task<WeatherSummary> GetCurrentAsync(string city, CancellationToken cancellationToken);
}