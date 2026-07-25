using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Authorization.Services;
using Restaurants.Infrastructure.DataSeeders;
using Restaurants.Infrastructure.Persistence;
using Restaurants.Infrastructure.Persistence.Services;
using Restaurants.Infrastructure.Repositories;

namespace Restaurants.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        
        var connectionString = configuration.GetConnectionString("RestaurantsDb");

        services.AddDbContext<RestaurantDbContext>(options => options.UseSqlServer(connectionString));

        services.AddIdentityApiEndpoints<User>()
                .AddRoles<IdentityRole<int>>()
                .AddEntityFrameworkStores<RestaurantDbContext>();
        
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<IDataSeeder, DataSeeder>();
        services.AddScoped<IAuditProcessor, AuditProcessor>();
        
        services.AddScoped<IRestaurantAuthorizationService, RestaurantAuthorizationService>();
    }
}