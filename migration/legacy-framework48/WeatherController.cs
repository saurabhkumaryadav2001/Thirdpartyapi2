using System.Threading.Tasks;
using System.Web.Http;
namespace LegacyWeatherApi
{
    // Classic ASP.NET Web API 2 controller.
    public class WeatherController : ApiController
    {
        [HttpGet]
        [Route("api/weather/current")]
        public async Task<IHttpActionResult> Current(string city)
        {
            if (string.IsNullOrWhiteSpace(city)) return BadRequest("city is required");
            var result = await new WeatherClient().GetCurrentAsync(city);
            return Ok(result);
        }
    }
}