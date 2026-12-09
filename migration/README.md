# .NET Framework 4.8 to .NET 8 Migration Lab

This folder is a learning migration exercise added alongside the existing .NET 8 Weather Integration API. The original app at src/WeatherIntegration.Api is already .NET 8; it remains unchanged.

We use .NET Framework 4.8 as the legacy baseline (the common final .NET Framework line), then show an equivalent .NET 8 Web API. If your real application targets 4.0 specifically, APIs and compiler capabilities may be more limited.

## Compare the patterns

| .NET Framework 4.8 | .NET 8 |
|---|---|
| Global.asax / WebApiConfig | Program.cs hosting |
| System.Web.Http.ApiController | Microsoft.AspNetCore.Mvc.ControllerBase |
| ConfigurationManager.AppSettings | IConfiguration + options |
| Manually created HttpClient | IHttpClientFactory / typed clients |
| packages.config | SDK-style PackageReference |
| HttpModules / exception filters | Middleware / MVC filters |
| IIS-only ASP.NET hosting | Kestrel, IIS hosting bundle, containers |

## Run the .NET 8 migration sample

Install .NET 8 SDK:

```bash
dotnet restore migration/net8-migration/WeatherMigration.sln
dotnet build migration/net8-migration/WeatherMigration.sln
dotnet run --project migration/net8-migration/src/WeatherMigration.Api
```

Swagger is enabled in Development at /swagger. It runs with a mock provider by default. Set WeatherApi:UseMockProvider to false to call Open-Meteo.

## Build the legacy sample

On Windows, install Visual Studio and the .NET Framework 4.8 Developer Pack. Open legacy-framework48/LegacyWeatherApi.csproj. It is a reference of Web API 2 patterns, not a deployable full old solution.

## Migration process

1. Inventory target frameworks, NuGet packages, System.Web usage, WCF, Windows-only APIs and deployment assumptions.
2. Create a migration branch and characterize current behaviour with tests.
3. Extract business logic from controllers and static helpers.
4. Convert to SDK-style projects and net8.0.
5. Replace configuration, dependency injection, controllers, filters and HTTP clients.
6. Replace unsupported packages/APIs.
7. Validate authentication, serialization, database behaviour, timeouts, retries and error responses.
8. Run integration tests and staged deployment with rollback.

Retargeting the project file alone is not a migration. ASP.NET Web Forms and classic MVC are not hosted directly on ASP.NET Core; they may need rehosting or redesign. WCF server hosting may need CoreWCF or a replacement.
