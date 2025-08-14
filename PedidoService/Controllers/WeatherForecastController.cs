using Microsoft.AspNetCore.Mvc;

namespace PedidoService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {

        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("stock-weather")]
        public async Task<string> GetStockWeather()
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("StockService");

                _logger.LogInformation("🔄 Llamando a StockService en: {BaseAddress}", httpClient.BaseAddress);

                var response = await httpClient.GetAsync("/WeatherForecast");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("✅ Respuesta exitosa de StockService");
                    return content;
                }
                else
                {
                    _logger.LogWarning("⚠️ StockService respondió con: {StatusCode}", response.StatusCode);
                    return $"Error: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error al llamar a StockService");
                return $"Error: {ex.Message}";
            }
        }

        [HttpGet("stock-weather-test")]
        public async Task<string> GetStockWeatherTest()
        {
            try
            {
                using var httpClient = new HttpClient();

                var response = await httpClient.GetAsync("http://stock-service:80/WeatherForecast");

                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}
