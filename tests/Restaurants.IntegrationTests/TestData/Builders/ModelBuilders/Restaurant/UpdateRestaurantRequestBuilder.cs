using Restaurants.API.Models.Restaurant;
using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Restaurant;

internal class UpdateRestaurantRequestBuilder
{
    private readonly UpdateRestaurantRequest _request = new()
    {
        Name = "Updated Name 1",
        Description = "Updated Description 1",
        CategoryId = TestConstants.ValidId,
        ContactNumber = "+12345678",
        Address = new AddressDto()
        {
            Country = "Default Country 1",
            City = "Default City 1",
            Street = "Default Street 1",
            PostalCode = "11111TEST",
        }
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
    
    internal UpdateRestaurantRequestBuilder WithContactNumber(string contactNumber)
    {
        _request.ContactNumber = contactNumber;
        return this;
    }
    
    internal UpdateRestaurantRequestBuilder WithAddress(AddressDto addressDto)
    {
        _request.Address = addressDto;
        return this;
    }
    
    internal UpdateRestaurantRequest Build() => _request;
}