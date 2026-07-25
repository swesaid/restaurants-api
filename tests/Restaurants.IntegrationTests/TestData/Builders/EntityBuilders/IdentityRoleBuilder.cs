using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Constants;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

public class IdentityRoleBuilder
{
    private readonly IdentityRole<int> _role = new()
    {
        Name = Roles.User,
        NormalizedName = Roles.User.ToUpper(),
    };

    public IdentityRoleBuilder WithName(string roleName)
    {
        _role.Name = roleName;
        _role.NormalizedName = roleName.ToUpper();
        return this;
    }
    
    public IdentityRole<int> Build() => _role;
}