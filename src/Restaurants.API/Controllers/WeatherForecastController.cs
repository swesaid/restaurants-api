using Microsoft.AspNetCore.Mvc;
using Restaurants.API.DTO;
using Restaurants.Application.Interfaces;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, 
                                     IWeatherForecastService weatherForecastService)
    {
        _logger = logger;
        _weatherForecastService = weatherForecastService;
    }

    [HttpPost("generate")]
    public IActionResult GenerateWeatherForecasts([FromQuery] int count, 
                                                  [FromBody] GenerateWeatherDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto, nameof(dto));
        
        if (count <= 0 || dto.MinimumTemperatureC >= dto.MaximumTemperatureC)
        {
            return BadRequest
                ("Either count is less than or equal to zero OR the minimum temperature is greater than or equal to the maximum temperature.");
        }
        
        var result = _weatherForecastService.Get(count, dto.MinimumTemperatureC, dto.MaximumTemperatureC);
        return Ok(result);
    }
}
