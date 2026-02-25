using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.Infrastructure.Authorization;

public class RestaurantUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole<int>>
{
    public RestaurantUserClaimsPrincipalFactory(UserManager<User> userManager, 
                                                RoleManager<IdentityRole<int>> roleManager, 
                                                IOptions<IdentityOptions> options) 
        : base(userManager, roleManager, options)
    {
    }
    
    public override async Task<ClaimsPrincipal> CreateAsync(User user)
    {
        var id = await GenerateClaimsAsync(user);

        if (!string.IsNullOrWhiteSpace(user.Country))
        {
            id.AddClaim(new Claim(AppClaimTypes.Country, user.Country));
        }

        if (user.DateOfBirth is not null)
        {
            id.AddClaim(new Claim(AppClaimTypes.DateOfBirth, user.DateOfBirth.Value.ToString(AppClaimTypes.DateOfBirthFormat)));
        }

        return new ClaimsPrincipal(id);
    }
}