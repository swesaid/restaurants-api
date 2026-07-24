using Restaurants.API.Models.Identity;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.User;

internal class RegisterUserRequestBuilder
{
    private readonly RegisterUserRequest _request = new()
    {
        Email = "testuser@hotmail.com",
        Password = "StrongPassword123!",
        Country = TestConstants.ValidCountry,
        DateOfBirth = TestConstants.ValidDateOfBirth,
        FirstName = "Test",
        LastName = "User",
        IsOwner = false,
    };

    internal RegisterUserRequestBuilder WithEmail(string email)
    {
        _request.Email = email;
        return this;
    }

    internal RegisterUserRequestBuilder WithPassword(string password)
    {
        _request.Password = password;
        return this;
    }

    internal RegisterUserRequestBuilder WithCountry(string country)
    {
        _request.Country = country;
        return this;
    }

    internal RegisterUserRequestBuilder WithDateOfBirth(DateOnly dateOfBirth)
    {
        _request.DateOfBirth = dateOfBirth;
        return this;
    }

    internal RegisterUserRequestBuilder WithFirstName(string firstName)
    {
        _request.FirstName = firstName;
        return this;
    }

    internal RegisterUserRequestBuilder WithLastName(string lastName)
    {
        _request.LastName = lastName;
        return this;
    }

    internal RegisterUserRequestBuilder AsOwner(bool isOwner = true)
    {
        _request.IsOwner = isOwner;
        return this;
    }

    internal RegisterUserRequest Build()
    {
        return _request;
    }
}