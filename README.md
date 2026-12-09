# ThirdPartyApi2 - Weather Integration (.NET 8)

A practical ASP.NET Core 8 Web API demonstrating how to integrate with an authenticated third-party REST API. This project consumes the current-weather endpoint from [OpenWeather](https://openweathermap.org/current).

Unlike the first repository's JSONPlaceholder sample, this project teaches **API-key authentication**, provider-specific error handling, configuration validation, and mapping an external provider response into your own API response.

## Features

- .NET 8 Web API with Swagger
- Typed `HttpClient` registered through `IHttpClientFactory`
- API-key authentication using the provider's documented `appid` query parameter
- Strongly typed provider DTOs and a separate client-facing response model
- Service and client layers with dependency injection
- URL-safe city query values
- Request cancellation and configurable timeout
- Dedicated handling for invalid credentials, unknown cities, provider failures, and timeouts
- Centralized exception middleware
- GitHub Actions build workflow

## External API

Provider: OpenWeather Current Weather API  
Documentation: https://openweathermap.org/current  
Base URL: `https://api.openweathermap.org/data/2.5/`  
Endpoint: `GET /weather?q={city}&appid={API_KEY}&units=metric`

You need a free/paid OpenWeather account and an API key. The key is **not included** in this repository.

## Architecture

```text
Swagger / Postman / Frontend
          |
          v
WeatherController
          |
          v
WeatherService
          |
          v
IWeatherApiClient
          |
          v
WeatherApiClient
          |
          | Typed HttpClient + API key
          v
OpenWeather Current Weather API
          |
          v
Provider JSON -> WeatherResponseDto
          |
          v
WeatherSummary (your API response)
```

## Prerequisites

- .NET 8 SDK
- OpenWeather API key
- Visual Studio 2022, VS Code, or Rider

Verify your SDK:

```bash
dotnet --version
```

## Configure your API key securely

Do not commit API keys to GitHub. Use .NET User Secrets for local development.

From the repository root:

```bash
dotnet user-secrets init --project src/WeatherIntegration.Api
dotnet user-secrets set "WeatherApi:ApiKey" "YOUR_OPENWEATHER_API_KEY" --project src/WeatherIntegration.Api
```

The base URL and timeout are already in `appsettings.json`. You can override them using User Secrets or environment variables:

**PowerShell**
```powershell
$env:WeatherApi__ApiKey = "YOUR_OPENWEATHER_API_KEY"
```

**Bash**
```bash
export WeatherApi__ApiKey="YOUR_OPENWEATHER_API_KEY"
```

Never paste your key into source code, screenshots, issue reports, or committed JSON files. Newly created OpenWeather keys may take some time before they become active.

## Run locally

```bash
dotnet restore WeatherIntegration.sln
dotnet run --project src/WeatherIntegration.Api
```

In Development, Swagger is enabled. Open the Swagger URL printed in your terminal.

To explicitly set the environment:

**PowerShell**
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/WeatherIntegration.Api
```

**Bash**
```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/WeatherIntegration.Api
```

## Test the endpoint

```http
GET /api/weather/current?city=Mumbai
```

Example using curl (replace the base URL with the address printed by your app):

```bash
curl "https://localhost:7001/api/weather/current?city=Mumbai" -k
```

Example successful response (values are illustrative):

```json
{
  "city": "Mumbai",
  "country": "IN",
  "temperatureCelsius": 29.5,
  "feelsLikeCelsius": 32.1,
  "humidityPercent": 70,
  "pressureHpa": 1008,
  "condition": "Clouds",
  "description": "scattered clouds",
  "windSpeedMetersPerSecond": 3.2
}
```

## Error responses

| Situation | Your API status | Meaning |
|---|---:|---|
| City missing or too long | 400 | Invalid caller input |
| City not found by provider | 404 | Unknown city |
| Provider rejects API key | 502 | Verify key/account |
| Provider connection or 5xx failure | 502 | Provider unavailable |
| Provider does not respond in time | 504 | Timeout |
| Missing key / invalid integration configuration | 503 | Configure provider |

Errors use a consistent response shape:

```json
{
  "statusCode": 502,
  "message": "The weather provider is currently unavailable.",
  "traceId": "..."
}
```

## Understand the important files

- `Program.cs`: registers options, typed HttpClient, services, middleware, and Swagger.
- `Configuration/WeatherApiOptions.cs`: maps provider configuration.
- `Clients/WeatherApiClient.cs`: builds and sends the HTTP request to OpenWeather.
- `Models/WeatherResponseDto.cs`: represents the JSON structure returned by OpenWeather.
- `Models/WeatherSummary.cs`: defines the clean response returned by your API.
- `Services/WeatherService.cs`: converts the provider DTO into your own application response.
- `Controllers/WeatherController.cs`: exposes your endpoint to callers.
- `Middleware/ExceptionHandlingMiddleware.cs`: converts known integration failures into consistent HTTP responses.

## Learning exercises

1. Add a forecast endpoint using the provider's forecast API.
2. Add response caching for repeated city requests.
3. Add rate limiting to protect your own API.
4. Add Polly/.NET resilience policies with bounded retries for transient failures. Avoid retrying non-idempotent operations blindly.
5. Write unit tests with a fake `HttpMessageHandler`.
6. Add structured logs, health checks, and metrics.

## Important production notes

- Keep provider credentials in a secret manager (Azure Key Vault, AWS Secrets Manager, or equivalent) outside local development.
- Never return provider API keys or raw provider error bodies to clients.
- Set sensible timeouts and cancellation tokens.
- Review the provider's rate limits, pricing, data licensing, and terms before production use.
- This is an educational integration sample; add authentication/authorization, rate limiting, caching, automated tests, and monitoring based on your requirements.
