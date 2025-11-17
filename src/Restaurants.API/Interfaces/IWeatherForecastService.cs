namespace Restaurants.API.Interfaces;

public interface IWeatherForecastService
{
    IEnumerable<WeatherForecast> Get(int resultsCount, int minimumTemperatureC, int maximumTemperatureC);
}