using Restaurants.API.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

internal class CreateRestaurantRequestBuilder
{
    private readonly CreateRestaurantRequest _request = new()
    {
        Name = "Default Name 1",
        Description = "Default Description 1",
        CategoryId = TestConstants.ValidId,
    };

    internal CreateRestaurantRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }

    internal CreateRestaurantRequestBuilder WithDescription(string description)
    {
        _request.Description = description;
        return this;
    }

    internal CreateRestaurantRequestBuilder WithCategoryId(int id)
    {
        _request.CategoryId = id;
        return this;
    }
    
    internal CreateRestaurantRequest Build() => _request;
}