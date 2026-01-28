using System.Security.Claims;
using Restaurants.Application.Users;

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

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
    
}