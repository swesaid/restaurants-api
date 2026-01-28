using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Common;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Infrastructure.Repositories;

internal class UserRepository : IUserRepository
{
    private readonly UserManager<User> _userManager;

    public UserRepository(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default) 
            => await _userManager.FindByIdAsync(userId.ToString());

    public async Task<Result> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        
        var result = await _userManager.UpdateAsync(user);

        var errors = result.Errors.Select(error => new Error(error.Code, error.Description));
        
        return !result.Succeeded ? Result.Failure(errors) : 
                                   Result.Success();
    }
}