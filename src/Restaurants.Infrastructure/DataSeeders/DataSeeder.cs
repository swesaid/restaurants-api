using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.ValueObjects;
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
            _logger.LogSeedingAbort();
            return;
        }
        
        _logger.LogSeedingStart();
        
        await SeedRolesAsync();
        await SeedUsersWithRolesAsync();
        
        await SeedRatingCategoriesAsync();
        await SeedCategoriesAsync();
        
        if (_context.ChangeTracker.HasChanges())
        {
            await _context.SaveChangesAsync(); 
        }
        
        await SeedRestaurantsAsync();
        
        if (_context.ChangeTracker.HasChanges())
        {
            await _context.SaveChangesAsync(); 
        }

        await SeedReviewsRepliesAndLikesAsync();
        
        if (_context.ChangeTracker.HasChanges())
        {
            await _context.SaveChangesAsync(); 
        }
        
        _logger.LogSeedingCompletion();
    }
    
    private async Task SeedRolesAsync()
    {
        if (!await _context.Roles.AnyAsync())
        {
            _logger.LogRolesSeeding();
            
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
            _logger.LogUsersWithRolesSeeding();
            
            var users = GetUsers();
            
            foreach (var user in users)
            {
                var result = await _userManager.CreateAsync(user, "Password123!");
                
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogUserSeedingFailure(user.Email!, errors);
                    
                    continue;
                }
                
                var roleName = GetRoleForUser(user.Email!);
                await _userManager.AddToRoleAsync(user, roleName);
            }
        }
    }
    
    private async Task SeedCategoriesAsync()
    {
        if (!await _context.Categories.AnyAsync())
        {
            _logger.LogCategoriesSeeding();
            
            var categories = GetCategories();
            await _context.Categories.AddRangeAsync(categories);
        }
    }

    private async Task SeedRatingCategoriesAsync()
    {
        if (!await _context.RatingCategories.AnyAsync())
        {
            var ratingCategories = GetRatingCategories();
            await _context.RatingCategories.AddRangeAsync(ratingCategories);
        }
    }

    private async Task SeedRestaurantsAsync()
    {
        if (!await _context.Restaurants.AnyAsync())
        {
            _logger.LogRestaurantsSeeding();
            
            var owner = await _context.Users.FirstOrDefaultAsync(u => u.Email == "owner@restaurant.com");
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Slug == "international");

            if (owner == null || category == null)
            {
                return;
            }
            
            var restaurants = GetRestaurants(owner.Id, category.Id);
            await _context.Restaurants.AddRangeAsync(restaurants);
        }
    }
    
    private async Task SeedReviewsRepliesAndLikesAsync()
    {
        if (!await _context.Reviews.AnyAsync())
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == "john.doe@hotmail.com");
            var owner = await _context.Users.FirstOrDefaultAsync(u => u.Email == "owner@restaurant.com");

            if (user is null || owner is null)
            {
                return;
            }
            
            var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.OwnerId == owner.Id);
            var ratingCategories = await _context.RatingCategories.ToListAsync();

            if (restaurant is null || !ratingCategories.Any())
            {
                return;
            }

            var review = new Review
            {
                Title = "Great crispy chicken!",
                ReviewText = "The food was hot and fresh. Wait time was a bit long though.",
                OverallRating = 4.0M,
                VisitDate = DateTimeOffset.UtcNow.AddDays(-2),
                UserId = user.Id,
                RestaurantId = restaurant.Id,
                Ratings = new List<ReviewRating>
                {
                    new() { RatingCategoryId = ratingCategories.First(c => c.Name == "Food Quality").Id, Score = 5.0M },
                    new() { RatingCategoryId = ratingCategories.First(c => c.Name == "Service").Id, Score = 3.0M }
                },
                Replies = new List<ReviewReply>
                {
                    new() { ReplyText = "Thank you for the feedback, John! We will work on our speed.", UserId = owner.Id }
                }
            };

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();

            await _context.ReviewLikes.AddAsync(new ReviewLike
            {
                ReviewId = review.Id,
                UserId = owner.Id
            });
        }
    }

    private static IEnumerable<Category> GetCategories()
    {
        var categoryNames = new[]
        {
            "Uncategorized",
            "International", "Casual", "Vegetarian", "Seafood", "Steakhouse",
            "Japanese", "Chinese", "Korean", "Thai", "Vietnamese", "Indian", "Central Asian",
            "Italian", "French", "Spanish", "Slavic", "Nordic",
            "Turkish", "Middle Eastern", "Mediterranean", "Caucasian",
            "Mexican", "Brazilian", "Caribbean"
        };

        return categoryNames.Select(name => new Category
        {
            Name = name,
            Slug = name.ToLower().Replace(" ", "-")
        });
    }
    
    private static IEnumerable<Restaurant> GetRestaurants(int ownerId, int categoryId)
    {
        List<Restaurant> restaurants =
        [
            new()
            {
                Name = "KFC",
                CategoryId = categoryId, 
                Description = "KFC (short for Kentucky Fried Chicken) is an American fast food restaurant chain.",
                ContactEmail = "contact@kfc.com",
                ContactNumber = "+48 22 123 45 67",
                HasDelivery = true,
                Latitude = 52.2297M,
                Longitude = 21.0122M,
                Address = new Address
                {
                    City = "Warsaw",
                    Street = "Marszalkowska 10",
                    PostalCode = "00-001",
                    Country = "Poland"
                },
                OwnerId = ownerId,
                Dishes =
                [
                    new() { Name = "Nashville Hot Chicken", Description = "Nashville Hot Chicken (10 pcs.)", Price = 10.30M, KiloCalories = 1200 },
                    new() { Name = "Chicken Nuggets", Description = "Chicken Nuggets (5 pcs.)", Price = 5.30M, KiloCalories = 450 }
                ],
            },
            new()
            {
                Name = "McDonald",
                CategoryId = categoryId,
                Description = "McDonald's Corporation operates and franchises McDonald's restaurants.",
                ContactEmail = "contact@mcdonald.com",
                ContactNumber = "+48 12 987 65 43",
                HasDelivery = true,
                Latitude = 50.0647M, 
                Longitude = 19.9450M,
                Address = new Address
                {
                    City = "Krakow",
                    Street = "Szewska 2",
                    PostalCode = "30-001",
                    Country = "Poland"
                },
                OwnerId = ownerId,
                Dishes = 
                [
                    new() { Name = "Big Mac", Description = "Big Mac Burger", Price = 15.50M, KiloCalories = 550 }
                ]
            }
        ];

        return restaurants;
    }
    
    private static IEnumerable<IdentityRole<int>> GetRoles()
    {
        return
        [
            new() { Name = Roles.Admin },
            new() { Name = Roles.Owner },
            new() { Name = Roles.User }
        ];
    }
    
    private static IEnumerable<User> GetUsers()
    {
        return
        [
            new() 
            { 
                UserName = "admin@restaurant.com",
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@restaurant.com", 
                EmailConfirmed = true
            },
            new() 
            { 
                UserName = "john.doe@hotmail.com",
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@hotmail.com", 
                EmailConfirmed = true 
            },
            new() 
            {
                UserName = "owner@restaurant.com",
                FirstName = "Owner",
                LastName = "User",
                Email = "owner@restaurant.com", 
                EmailConfirmed = true 
            },
        ];
    }
    
    private static string GetRoleForUser(string email)
    {
        return email switch
        {
            "admin@restaurant.com" => Roles.Admin,
            "owner@restaurant.com" => Roles.Owner,
            _ => Roles.User
        };
    }

    private static IEnumerable<RatingCategory> GetRatingCategories()
    {
        return new List<RatingCategory>
        {
            new() { Name = "Food Quality" },
            new() { Name = "Service" },
            new() { Name = "Atmosphere" },
            new() { Name = "Value for Money" }
        };
    }
}