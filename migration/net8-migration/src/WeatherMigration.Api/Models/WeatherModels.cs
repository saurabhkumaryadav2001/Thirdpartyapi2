namespace WeatherMigration.Api.Models;
public sealed record WeatherSummary(string City, double TemperatureCelsius, string Provider);
internal sealed class GeoResponse { public GeoLocation[]? Results { get; set; } }
internal sealed class GeoLocation { public string Name { get; set; } = ""; public double Latitude { get; set; } public double Longitude { get; set; } }
internal sealed class ForecastResponse { public CurrentWeather? Current { get; set; } }
internal sealed class CurrentWeather { public double Temperature_2m { get; set; } }