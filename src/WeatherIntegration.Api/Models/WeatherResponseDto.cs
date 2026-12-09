using System.Text.Json.Serialization;

namespace WeatherIntegration.Api.Models;

public sealed class WeatherResponseDto
{
    [JsonPropertyName("name")]
    public string City { get; init; } = string.Empty;

    [JsonPropertyName("sys")]
    public WeatherSystemDto System { get; init; } = new();

    [JsonPropertyName("main")]
    public MainWeatherDto Main { get; init; } = new();

    [JsonPropertyName("weather")]
    public List<WeatherConditionDto> Conditions { get; init; } = [];

    [JsonPropertyName("wind")]
    public WindDto Wind { get; init; } = new();
}

public sealed class WeatherSystemDto
{
    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;
}

public sealed class MainWeatherDto
{
    [JsonPropertyName("temp")]
    public double TemperatureCelsius { get; init; }

    [JsonPropertyName("feels_like")]
    public double FeelsLikeCelsius { get; init; }

    [JsonPropertyName("humidity")]
    public int HumidityPercent { get; init; }

    [JsonPropertyName("pressure")]
    public int PressureHpa { get; init; }
}

public sealed class WeatherConditionDto
{
    [JsonPropertyName("main")]
    public string Main { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;
}

public sealed class WindDto
{
    [JsonPropertyName("speed")]
    public double SpeedMetersPerSecond { get; init; }
}
