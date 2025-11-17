using Restaurants.Application.Interfaces;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Services;

public class WeatherForecastService : IWeatherForecastService
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];
    
    public IEnumerable<WeatherForecast> Get(int resultsCount, int minimumTemperatureC, int maximumTemperatureC)
    {
        return Enumerable.Range(1, resultsCount).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(minimumTemperatureC, maximumTemperatureC + 1),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        }).ToArray();
    }
}