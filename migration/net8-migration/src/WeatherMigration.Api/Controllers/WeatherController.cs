using Microsoft.AspNetCore.Mvc;
using WeatherMigration.Api.Services;
namespace WeatherMigration.Api.Controllers;
[ApiController]
[Route("api/weather")]
public sealed class WeatherController(WeatherService service) : ControllerBase
{
    [HttpGet("current")]
    public async Task<IActionResult> Current([FromQuery] string city, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city) || city.Length > 100)
            return BadRequest(new { message = "Provide a city between 1 and 100 characters." });
        try { return Ok(await service.GetCurrentAsync(city, ct)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}