using Restaurants.API.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

public class CreateRestaurantRequestBuilder
{
    private readonly CreateRestaurantRequest _request = new()
    {
        Name = "Default Name 1",
        Description = "Default Description 1",
        CategoryId = TestConstants.ValidId,
    };

    public CreateRestaurantRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }

    public CreateRestaurantRequestBuilder WithDescription(string description)
    {
        _request.Description = description;
        return this;
    }

    public CreateRestaurantRequestBuilder WithCategoryId(int id)
    {
        _request.CategoryId = id;
        return this;
    }
    
    public CreateRestaurantRequest Build() => _request;
}