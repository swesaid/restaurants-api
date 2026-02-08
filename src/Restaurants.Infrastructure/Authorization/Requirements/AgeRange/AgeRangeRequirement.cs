using Microsoft.AspNetCore.Authorization;

namespace Restaurants.Infrastructure.Authorization.Requirements.AgeRange;

internal class AgeRangeRequirement : IAuthorizationRequirement
{
    public int MinimumAge { get; }
    public int MaximumAge { get; }

    public AgeRangeRequirement(int minimumAge, int maximumAge)
    {
        MinimumAge = minimumAge;
        MaximumAge = maximumAge;
    }
}