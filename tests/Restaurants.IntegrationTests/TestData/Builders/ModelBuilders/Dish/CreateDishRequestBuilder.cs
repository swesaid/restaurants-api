using Restaurants.API.Models.Dish;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Dish;

public class CreateDishRequestBuilder
{
    private readonly CreateDishRequest _request = new()
    {
        Name = "Default Dish Name",
        Description = "Default Dish Description",
        Price = 15.0m
    };

    public CreateDishRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }
    
    public CreateDishRequestBuilder WithDescription(string description)
    {
        _request.Description = description;
        return this;
    }
    
    public CreateDishRequestBuilder WithPrice(decimal price)
    {
        _request.Price = price;
        return this;
    }
    
    public CreateDishRequest Build() => _request;
}