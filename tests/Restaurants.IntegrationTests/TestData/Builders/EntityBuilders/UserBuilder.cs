using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class UserBuilder
{
    private readonly User _user = new User
    {
        UserName = "default@test.com",
        Email = "default@test.com",
        EmailConfirmed = true
    };
    
    internal UserBuilder WithId(int id)
    {
        _user.Id = id;
        return this;
    }
    
    internal UserBuilder WithEmail(string email)
    {
        _user.Email = email;
        _user.UserName = email;
        return this;
    }
    
    internal User Build() => _user;
}