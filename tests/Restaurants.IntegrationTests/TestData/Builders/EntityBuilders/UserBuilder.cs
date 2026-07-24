using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class UserBuilder
{
    private readonly User _user = new User
    {
        UserName = "default@test.com",
        Email = "default@test.com",
        EmailConfirmed = true,
        FirstName = "Test",
        LastName = "User",
        Country = TestConstants.ValidCountry,
        DateOfBirth = TestConstants.ValidDateOfBirth,
        SecurityStamp = Guid.NewGuid().ToString(),
        ConcurrencyStamp = Guid.NewGuid().ToString()
    };
    
    internal UserBuilder WithId(int id)
    {
        _user.Id = id;
        return this;
    }
    
    internal UserBuilder WithEmail(string email)
    {
        _user.Email = email;
        _user.NormalizedEmail = email.ToUpper();
        _user.UserName = email;
        _user.NormalizedUserName = email.ToUpper();
        
        return this;
    }

    internal UserBuilder WithDateOfBirth(DateOnly dateOfBirth)
    {
        _user.DateOfBirth = dateOfBirth;
        return this;
    }    
    
    internal User Build() => _user;
}