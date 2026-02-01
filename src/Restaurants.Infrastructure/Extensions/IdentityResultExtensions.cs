using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Common;

namespace Restaurants.Infrastructure.Extensions;

public static class IdentityResultExtensions
{
    public static Result ToResult(this IdentityResult identityResult)
    {
        ArgumentNullException.ThrowIfNull(identityResult);

        if (identityResult.Succeeded)
        {
            return Result.Success();
        }

        var errors = identityResult.Errors.Select(error => new Error(error.Code, error.Description));
        return Result.Failure(errors);
    }
}