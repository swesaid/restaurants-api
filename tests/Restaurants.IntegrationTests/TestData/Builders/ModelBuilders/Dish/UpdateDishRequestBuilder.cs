using Restaurants.API.Models.Dish;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Dish;

public class UpdateDishRequestBuilder
{
    private readonly UpdateDishRequest _request = new()
    {
        Name = "Default Dish Name",
        Description = "Default Dish Description",
        Price = 15.0m
    };

    public UpdateDishRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }
    
    public UpdateDishRequestBuilder WithDescription(string description)
    {
        _request.Description = description;
        return this;
    }
    
    public UpdateDishRequestBuilder WithPrice(decimal price)
    {
        _request.Price = price;
        return this;
    }
    
    public UpdateDishRequest Build() => _request;
}