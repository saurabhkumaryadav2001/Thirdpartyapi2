namespace WeatherMigration.Api.Configuration;
public sealed class WeatherApiOptions
{
    public const string SectionName = "WeatherApi";
    public string BaseUrl { get; set; } = "https://api.open-meteo.com/v1/";
    public int TimeoutSeconds { get; set; } = 10;
}