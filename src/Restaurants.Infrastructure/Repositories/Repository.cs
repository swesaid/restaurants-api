using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;

internal class Repository<T> : IRepository<T> where T : class, IEntity
{
    private readonly RestaurantDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(RestaurantDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }


    public async Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null, 
                                                  Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, 
                                                  bool track = true,
                                                  CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();

        if (include is not null)
        {
            query = include(query);
        }

        if (orderBy is not null)
        {
            query = orderBy(query);
        }

        if (!track)
        {
            query = query.AsNoTracking();
        }
        
        return await query.ToListAsync(cancellationToken);
    }

    public IQueryable<T> GetQueryable(Expression<Func<T, bool>>? filter = null, 
                                      Func<IQueryable<T>, IQueryable<T>>? include = null, 
                                      Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, 
                                      bool track = true)
    {
        var query = _dbSet.AsQueryable();

        if (filter is not null)
        {
            query = query.Where(filter);
        }
        
        if (include is not null)
        {
            query = include(query);
        }

        if (orderBy is not null)
        {
            query = orderBy(query);
        }

        if (!track)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    public async Task<T?> GetByIdAsync(int id, 
                                       Func<IQueryable<T>, IQueryable<T>>? include = null, 
                                       bool track = true, 
                                       CancellationToken cancellationToken = default)
    {
        if (include is null && !track)
        {
            return await _dbSet.FindAsync(id, cancellationToken);
        }
        
        var query = _dbSet.AsQueryable();
        
        if (!track)
        {
            query = query.AsNoTracking();
        }

        if (include is not null)
        {
            query = include(query);
        }   
        
        return await query.FirstOrDefaultAsync(e=> e.Id == id, cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public void Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
    }

    public void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Update(entity);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) 
            => await _context.SaveChangesAsync(cancellationToken);
}