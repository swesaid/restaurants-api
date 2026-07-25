using Restaurants.API.Models.User;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.User;

public class UpdateCurrentUserRequestBuilder
{
    private readonly UpdateCurrentUserRequest _request = new();

    public UpdateCurrentUserRequestBuilder WithCountry(string country)
    {
        _request.Country = country;
        return this;
    }
    
    public UpdateCurrentUserRequestBuilder WithDateOfBirth(DateOnly dateOfBirth)
    {
        _request.DateOfBirth = dateOfBirth;
        return this;
    }
    
    public UpdateCurrentUserRequest Build() => _request;
}