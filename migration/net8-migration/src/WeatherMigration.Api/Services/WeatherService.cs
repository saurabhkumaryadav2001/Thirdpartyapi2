using WeatherMigration.Api.Clients;
using WeatherMigration.Api.Models;
namespace WeatherMigration.Api.Services;
public sealed class WeatherService(IWeatherApiClient client)
{
    public Task<WeatherSummary> GetCurrentAsync(string city, CancellationToken ct) => client.GetCurrentAsync(city, ct);
}