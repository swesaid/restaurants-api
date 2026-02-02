using System.Globalization;
using System.Security.Claims;
using Restaurants.Application.Users;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.API.Contexts;

internal class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public int? UserId
    {
        get
        {
            var idClaim = User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(idClaim, out var userId))
            {
                return userId;
            }
            return null;
        }
    }
    
    public string? UserEmail => User?.FindFirstValue(ClaimTypes.Email);
    
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public DateOnly? DateOfBirth
    {
        get
        {
            var dateOfBirthClaim = User?.FindFirstValue(AppClaimTypes.DateOfBirth);

            if (DateOnly.TryParseExact(dateOfBirthClaim, 
                                         AppClaimTypes.DateOfBirthFormat, 
                                         CultureInfo.InvariantCulture,
                                         DateTimeStyles.None, 
                                         out var dateOfBirth))
            {
                return dateOfBirth;
            }

            return null;
        }
    }
    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
}