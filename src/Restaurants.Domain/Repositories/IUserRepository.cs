using Restaurants.Domain.Common;
using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(User user, CancellationToken cancellationToken = default);
}