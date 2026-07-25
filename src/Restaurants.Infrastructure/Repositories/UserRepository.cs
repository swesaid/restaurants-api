using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Common;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Extensions;

namespace Restaurants.Infrastructure.Repositories;

internal class UserRepository : IUserRepository
{
    private readonly UserManager<User> _userManager;

    public UserRepository(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<User?> GetByIdAsync(int userId)
        => await _userManager.FindByIdAsync(userId.ToString());

    public async Task<Result> UpdateAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var identityResult = await _userManager.UpdateAsync(user);

        return identityResult.ToResult();
    }

    public async Task<Result> AssignUserToRoleAsync(User user, string role)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        if (await _userManager.IsInRoleAsync(user, role))
        {
            return Result.Success();
        }

        var identityResult = await _userManager.AddToRoleAsync(user, role);

        return identityResult.ToResult();
    }

    public async Task<IEnumerable<string>> GetRolesAsync(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return roles;
    }

    public async Task<Result> RemoveUserFromRoleAsync(User user, string role)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        if (!await _userManager.IsInRoleAsync(user, role))
        {
            return Result.Success();
        }

        var identityResult = await _userManager.RemoveFromRoleAsync(user, role);

        return identityResult.ToResult();
    }

    public async Task<DateOnly?> GetDateOfBirthAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _userManager.Users.Where(u => u.Id == userId)
                                       .Select(u => u.DateOfBirth)
                                       .FirstOrDefaultAsync(cancellationToken);
    }
    
    public async Task<Result> RegisterAsync(User user, string password, bool isOwner, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return createResult.ToResult();
        }

        var roles = isOwner ? new[] { Roles.User, Roles.Owner } : 
                              new[] { Roles.User };

        var roleResult = await _userManager.AddToRolesAsync(user, roles);
        if (!roleResult.Succeeded)
        {
            return roleResult.ToResult();
        }

        return Result.Success();
    }
}