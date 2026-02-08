using System.Linq.Expressions;
using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IRepository<T> where T : IEntity
{
    Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null, 
                                     Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                                     bool track = true, 
                                     CancellationToken cancellationToken = default);
    
    IQueryable<T> GetQueryable(Expression<Func<T, bool>>? filter = null,
                               Func<IQueryable<T>, IQueryable<T>>? include = null, 
                               Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                               bool track = true);
    
    Task<T?> GetByIdAsync(int id, 
                          Func<IQueryable<T>, IQueryable<T>>? include = null,
                          bool track = true, 
                          CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Delete(T entity);
    void Update(T entity); 
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}