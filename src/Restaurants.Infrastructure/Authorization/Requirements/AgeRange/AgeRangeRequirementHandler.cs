using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Extensions;
using Restaurants.Application.Users;

namespace Restaurants.Infrastructure.Authorization.Requirements.AgeRange;

internal class AgeRangeRequirementHandler : AuthorizationHandler<AgeRangeRequirement>
{
    private readonly ILogger<AgeRangeRequirementHandler> _logger;
    private readonly IUserContext _userContext;

    public AgeRangeRequirementHandler(ILogger<AgeRangeRequirementHandler> logger,
                                      IUserContext userContext)
    {
        _logger = logger;
        _userContext = userContext;
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AgeRangeRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);

        if (!_userContext.DateOfBirth.HasValue || !_userContext.UserId.HasValue)
        {
            _logger.LogAuthorizationRequirementFailure(nameof(AgeRangeRequirement));
            return Task.CompletedTask;
        }

        bool hasValidAge = _userContext.DateOfBirth.Value.IsWithinAgeRange(requirement.MinimumAge, requirement.MaximumAge);

        if (hasValidAge)
        {
            _logger.LogAuthorizationRequirementSuccess(_userContext.UserId.Value, nameof(AgeRangeRequirement));
            context.Succeed(requirement);
        }
        else
        {
            _logger.LogAuthorizationRequirementFailure(_userContext.UserId.Value, nameof(AgeRangeRequirement));
        }
        
        return Task.CompletedTask;
    }
}