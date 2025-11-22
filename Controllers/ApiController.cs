using Microsoft.AspNetCore.Mvc;

namespace AnimalsApp.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        private readonly HttpClient _http;

        public ApiController(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient();
        }

        [HttpGet("weather")]
        public async Task<IActionResult> GetWeather(double lat = 56.95, double lon = 24.10)
        {
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";
            try
            {
                var json = await _http.GetStringAsync(url);
                return Content(json, "application/json");
            }
            catch
            {
                return StatusCode(500, new { error = "Weather service unavailable" });
            }
        }
    }
}
