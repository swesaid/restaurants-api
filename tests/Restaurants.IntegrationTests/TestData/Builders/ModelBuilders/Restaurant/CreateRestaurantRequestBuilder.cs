using Restaurants.API.Models.Restaurant;
using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Restaurant;

internal class CreateRestaurantRequestBuilder
{
    private readonly CreateRestaurantRequest _request = new()
    {
        Name = "Default Name 1",
        Description = "Default Description 1",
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
    
    internal CreateRestaurantRequestBuilder WithContactNumber(string contactNumber)
    {
        _request.ContactNumber = contactNumber;
        return this;
    }
    
    internal CreateRestaurantRequestBuilder WithAddress(AddressDto addressDto)
    {
        _request.Address = addressDto;
        return this;
    }
    
    internal CreateRestaurantRequest Build() => _request;
}