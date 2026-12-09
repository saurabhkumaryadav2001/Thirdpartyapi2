using Microsoft.AspNetCore.Mvc;
using WeatherIntegration.Api.Models;
using WeatherIntegration.Api.Services;

namespace WeatherIntegration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WeatherController(WeatherService weatherService) : ControllerBase
{
    /// <summary>Gets current weather for a city from the external weather provider.</summary>
    /// <param name="city">City name, for example Mumbai or London.</param>
    [HttpGet("current")]
    [ProducesResponseType(typeof(WeatherSummary), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
    public async Task<IActionResult> GetCurrent(
        [FromQuery] string city,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(city) || city.Trim().Length > 100)
        {
            return BadRequest(new
            {
                message = "City is required and must be at most 100 characters."
            });
        }

        var weather = await weatherService.GetCurrentWeatherAsync(city.Trim(), cancellationToken);
        return Ok(weather);
    }
}
