using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using WeatherIntegration.Api.Configuration;
using WeatherIntegration.Api.Models;

namespace WeatherIntegration.Api.Clients;

public sealed class WeatherApiClient(
    HttpClient httpClient,
    IOptions<WeatherApiOptions> options,
    ILogger<WeatherApiClient> logger) : IWeatherApiClient
{
    public async Task<WeatherResponseDto> GetCurrentWeatherAsync(
        string city,
        CancellationToken cancellationToken)
    {
        var apiKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Weather API key is missing. Configure it using the WeatherApi:ApiKey setting.");
        }

        var escapedCity = Uri.EscapeDataString(city);
        var escapedKey = Uri.EscapeDataString(apiKey);
        var requestUri = $"weather?q={escapedCity}&appid={escapedKey}&units=metric";

        using var response = await httpClient.GetAsync(requestUri, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new WeatherCityNotFoundException(city);
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.Forbidden)
        {
            logger.LogWarning("Weather provider rejected the configured credentials (HTTP {StatusCode}).",
                (int)response.StatusCode);
            throw new WeatherProviderAuthenticationException();
        }

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.LogWarning("Weather provider returned HTTP {StatusCode}. Body: {Body}",
                (int)response.StatusCode,
                responseBody.Length > 500 ? responseBody[..500] : responseBody);
            throw new HttpRequestException(
                $"Weather provider returned HTTP {(int)response.StatusCode}.",
                null,
                response.StatusCode);
        }

        var result = await response.Content.ReadFromJsonAsync<WeatherResponseDto>(
            cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "Weather provider returned an empty or invalid response.");
    }
}

public sealed class WeatherCityNotFoundException(string city)
    : Exception($"No weather information was found for '{city}'.");

public sealed class WeatherProviderAuthenticationException()
    : Exception("Weather provider rejected the API key. Check your configured credentials.");
