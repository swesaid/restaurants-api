using Restaurants.Domain.Common;
using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId);
    Task<Result> UpdateAsync(User user);
    Task<Result> AssignUserToRoleAsync(User user, string role);
    Task<Result> RemoveUserFromRoleAsync(User user, string role);
    Task<IEnumerable<string>> GetRolesAsync(User user);
    Task<DateOnly?> GetDateOfBirthAsync(int userId, CancellationToken cancellationToken = default);
    Task<Result> RegisterAsync(User user, string password, bool isOwner, CancellationToken cancellationToken = default);
}