using Restaurants.API.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

public class UpdateRestaurantRequestBuilder
{
    private readonly UpdateRestaurantRequest _request = new()
    {
        Name = "Updated Name 1",
        Description = "Updated Description 1",
        CategoryId = TestConstants.ValidId,
    };

    public UpdateRestaurantRequestBuilder WithName(string name)
    {
        _request.Name = name;
        return this;
    }

    public UpdateRestaurantRequestBuilder WithCategoryId(int categoryId)
    {
        _request.CategoryId = categoryId;
        return this;
    }
    
    public UpdateRestaurantRequest Build() => _request;
}