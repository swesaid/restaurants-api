using Restaurants.API.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

internal class UpdateRestaurantRequestBuilder
{
    private readonly UpdateRestaurantRequest _request = new()
    {
        Name = "Updated Name 1",
        Description = "Updated Description 1",
        CategoryId = TestConstants.ValidId,
    };

    internal UpdateRestaurantRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }

    internal UpdateRestaurantRequestBuilder WithCategoryId(int categoryId)
    {
        _request.CategoryId = categoryId;
        return this;
    }
    
    internal UpdateRestaurantRequest Build() => _request;
}