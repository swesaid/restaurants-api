using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.DataSeeders;

internal class DataSeeder : IDataSeeder
{
    private readonly RestaurantDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly ILogger<DataSeeder> _logger;
    
    public DataSeeder(RestaurantDbContext context, 
                      UserManager<User> userManager, 
                      RoleManager<IdentityRole<int>> roleManager, 
                      ILogger<DataSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (!await _context.Database.CanConnectAsync())
        {
            _logger.LogError("Database connection failed. Seeding aborted.");
            return;
        }
        
        _logger.LogInformation("Seeding database...");
        
        await SeedRestaurantsAsync();
        await SeedRolesAsync();
        await SeedUsersWithRolesAsync();
        
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Database seeding completed.");
    }

    private async Task SeedRolesAsync()
    {
        if (!await _context.Roles.AnyAsync())
        {
            _logger.LogInformation("Seeding Roles...");
            
            var roles = GetRoles();
            
            foreach (var role in roles)
            {
                await _roleManager.CreateAsync(role);
            }
        }
    }

    private async Task SeedUsersWithRolesAsync()
    {
        if (!await _context.Users.AnyAsync())
        {
            _logger.LogInformation("Seeding Users and adding them to roles...");
            
            var users = GetUsers();
            
            foreach (var user in users)
            {
                var result = await _userManager.CreateAsync(user, "Password123!");
                
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to seed user {Email}. Errors: {Errors}", user.Email, errors);
                    
                    continue;
                }
                
                var roleName = GetRoleForUser(user.Email!);
                await _userManager.AddToRoleAsync(user, roleName);
            }
        }
    }

    private async Task SeedRestaurantsAsync()
    {
        if (!await _context.Restaurants.AnyAsync())
        {
            _logger.LogInformation("Seeding Restaurants...");
            
            var restaurants = GetRestaurants();
            await _context.Restaurants.AddRangeAsync(restaurants);
        }
    }
    
    private static IEnumerable<Restaurant> GetRestaurants()
    {
        List<Restaurant> restaurants =
        [
            new()
            {
                Name = "KFC",
                Category = "Casual", 
                Description = "KFC (short for Kentucky Fried Chicken) is an American fast food restaurant chain.",
                ContactEmail = "contact@kfc.com",
                HasDelivery = true,
                Dishes =
                [
                    new()
                    {
                        Name = "Nashville Hot Chicken",
                        Description = "Nashville Hot Chicken (10 pcs.)",
                        Price = 10.30M,
                        KiloCalories = 1200,
                    },
                    new()
                    {
                        Name = "Chicken Nuggets",
                        Description = "Chicken Nuggets (5 pcs.)",
                        Price = 5.30M,
                        KiloCalories = 450,
                    },
                ],
                Address = new()
                {
                    City = "Warsaw",
                    Street = "Marszalkowska 10",
                    PostalCode = "00-001"
                }
            },
            new()
            {
                Name = "McDonald",
                Category = "Casual",
                Description = "McDonald's Corporation operates and franchises McDonald's restaurants.",
                ContactEmail = "contact@mcdonald.com",
                HasDelivery = true,
                Address = new Address()
                {
                    City = "Krakow",
                    Street = "Szewska 2",
                    PostalCode = "30-001"
                },
                Dishes = 
                [
                    new() 
                    {
                        Name = "Big Mac",
                        Description = "Big Mac Burger",
                        Price = 15.50M,
                        KiloCalories = 550
                    }
                ]
            }
        ];

        return restaurants;
    }
    
    private static IEnumerable<IdentityRole<int>> GetRoles()
    {
        return
        [
            new() { Name = DomainConstants.AdminRole },
            new() { Name = DomainConstants.UserRole },
            new() { Name = DomainConstants.OwnerRole }
        ];
    }
    
    private static IEnumerable<User> GetUsers()
    {
        return
        [
            new() 
            { 
                UserName = "admin@restaurant.com", 
                Email = "admin@restaurant.com", 
                EmailConfirmed = true 
            },
            new() 
            { 
                UserName = "john.doe@hotmail.com", 
                Email = "john.doe@hotmail.com", 
                EmailConfirmed = true 
            },
            new() 
            { 
                UserName = "owner@restaurant.com", 
                Email = "owner@restaurant.com", 
                EmailConfirmed = true 
            },
        ];
    }
    
    private static string GetRoleForUser(string email)
    {
        return email switch
        {
            "admin@restaurant.com" => DomainConstants.AdminRole,
            "owner@restaurant.com" => DomainConstants.OwnerRole,
            _ => DomainConstants.UserRole
        };
    }
}