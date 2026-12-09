using System.Net;
using System.Text.Json;
using WeatherIntegration.Api.Clients;

namespace WeatherIntegration.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (WeatherCityNotFoundException exception)
        {
            await WriteErrorAsync(context, HttpStatusCode.NotFound, exception.Message);
        }
        catch (WeatherProviderAuthenticationException exception)
        {
            logger.LogError(exception, "Weather provider authentication failed.");
            await WriteErrorAsync(context, HttpStatusCode.BadGateway,
                "The weather provider rejected the server credentials.");
        }
        catch (TaskCanceledException exception) when (!context.RequestAborted.IsCancellationRequested)
        {
            logger.LogError(exception, "Weather provider request timed out.");
            await WriteErrorAsync(context, HttpStatusCode.GatewayTimeout,
                "The weather provider did not respond in time. Please try again.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Weather provider HTTP request failed.");
            await WriteErrorAsync(context, HttpStatusCode.BadGateway,
                "The weather provider is currently unavailable.");
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "Weather integration configuration or response error.");
            await WriteErrorAsync(context, HttpStatusCode.ServiceUnavailable,
                "The weather integration is not configured correctly.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled API exception.");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError,
                "An unexpected server error occurred.");
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            statusCode = (int)statusCode,
            message,
            traceId = context.TraceIdentifier
        }));
    }
}
