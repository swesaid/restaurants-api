using Restaurants.Domain.Entities;

namespace Restaurants.Application.Interfaces;

public interface IWeatherForecastService
{
    IEnumerable<WeatherForecast> Get(int resultsCount, int minimumTemperatureC, int maximumTemperatureC);
}