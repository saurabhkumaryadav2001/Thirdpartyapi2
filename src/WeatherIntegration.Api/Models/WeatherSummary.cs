namespace WeatherIntegration.Api.Models;

public sealed record WeatherSummary(
    string City,
    string Country,
    double TemperatureCelsius,
    double FeelsLikeCelsius,
    int HumidityPercent,
    int PressureHpa,
    string Condition,
    string Description,
    double WindSpeedMetersPerSecond);
