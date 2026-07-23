using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.IntegrationTests.Configurations;
using Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Dish;

namespace Restaurants.IntegrationTests.Controllers;

public class DishControllerTests : IntegrationTestBase
{
    private const string RequestUri = "api/restaurants";

    public DishControllerTests(CustomApiFactory factory)
        : base(factory)
    {
    }

    [Theory]
    [InlineData(-1, 1, 5)]
    [InlineData(1, 0, 10)]
    [InlineData(1, 5000, 3)]
    
    public async Task GetAllDishesOfRestaurant_ForInvalidInput_ShouldReturnBadRequest(int restaurantId, int page, int pageSize)
    {
        //Arrange, Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurantId}/dishes?Page={page}&PageSize={pageSize}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });

        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
        });
    }

    [Fact]
    
    public async Task GetAllDishesOfRestaurant_ForNonExistingRestaurant_ShouldReturnNotFound()
    {
        //Arrange, Act
        var response = await Client.GetAsync($"{RequestUri}/{TestConstants.ValidId}/dishes");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });

        Assert.Multiple(() =>
        {
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }

    [Fact]

    public async Task GetAllDishesOfRestaurant_WithoutPaginationParameters_AppliesDefaultPagination()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);
        
        var expectedDishes = new List<string> { "Gnocchi", "Spaghetti Carbonara", "Osso Buco", "Lasagna", "Tiramisu" };
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}/dishes");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<DishDto>>();
        
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(6, pagedResult.TotalItemsCount);
            Assert.Equal(5, pagedResult.Items.Count);
        });
        
        var dishNames = GetDishNames(pagedResult.Items);
        
        Assert.Equivalent(expectedDishes, dishNames);
    }

    [Fact]

    public async Task GetAllDishesOfRestaurant_ForValidPaginationValues_ReturnsOk()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);

        var expectedDishes = new List<string> { "Saltimbocca" };
        
        const int page = 2, pageSize = 5;
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}/dishes?Page={page}&PageSize={pageSize}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<DishDto>>();
        
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(page, pagedResult.Page);
            Assert.Equal(pageSize, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(6, pagedResult.TotalItemsCount);
            Assert.Single(pagedResult.Items);
        });
        
        var dishNames = GetDishNames(pagedResult.Items);
        
        Assert.Equivalent(expectedDishes, dishNames);
    }

    [Fact]
    
    public async Task GetAllDishesOfRestaurant_ForSubmittedSearchTerm_ReturnsDishNamesContainingSearchTerm()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);

        string searchTerm = "g";
        var expectedDishes = new List<string>{"Gnocchi", "Lasagna", "Spaghetti Carbonara"};
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}/dishes?Search={searchTerm}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<DishDto>>();

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(1, pagedResult.TotalPages);
            Assert.Equal(3, pagedResult.TotalItemsCount);
            Assert.Equal(3, pagedResult.Items.Count);
        });
        
        var dishNames = GetDishNames(pagedResult.Items);
        
        Assert.Equivalent(expectedDishes, dishNames);
    }

    [Fact]

    public async Task GetAllDishesOfRestaurant_ForValidSortParameters_ReturnsSortedDishes()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);

        string sortBy = "price", sortOrder = "asc";
        var expectedDishes = new List<string>{"Tiramisu", "Gnocchi", "Spaghetti Carbonara", "Lasagna", "Saltimbocca"};
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}/dishes?SortBy={sortBy}&SortOrder={sortOrder}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<DishDto>>();

        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(6, pagedResult.TotalItemsCount);
            Assert.Equal(5, pagedResult.Items.Count);
        });
        
        var dishNames = GetDishNames(pagedResult.Items);
        
        Assert.Equal(expectedDishes.Count, dishNames.Count);

        for (int i = 0; i < dishNames.Count; i++)
        {
            Assert.Equal(expectedDishes[i], dishNames[i]);
        }
    }

    [Fact]

    public async Task GetAllDishesOfRestaurant_ForAllQueryParameters_ReturnsDishesCorrectly()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);
        
        var paginationQuery = "Page=1&PageSize=10";
        var searchQuery = "Search=l";
        var sortQuery = "SortBy=kilocalories&SortOrder=desc";
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}/dishes?{paginationQuery}&{searchQuery}&{sortQuery}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<DishDto>>();

        //Assert
        Assert.NotNull(pagedResult);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(10, pagedResult.PageSize);
            Assert.Equal(1, pagedResult.TotalPages);
            Assert.Equal(2, pagedResult.Items.Count);
            Assert.Equal(2, pagedResult.TotalItemsCount);
        });
        
        var dishNames = GetDishNames(pagedResult.Items);
        
        Assert.Equal("Lasagna", dishNames[0]);
        Assert.Equal("Saltimbocca", dishNames[^1]);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 0 )]

    public async Task GetDishOfRestaurant_ForInvalidIds_ReturnsBadRequest(int restaurantId, int dishId)
    {
        //Arrange, Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurantId}/dishes/{dishId}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Invalid Input", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
        });
    }
    
    [Fact]
    
    public async Task GetDishOfRestaurant_ForNonExistingDish_ReturnsNotFound()
    {
        //Arrange
        var restaurantId = (await SeedRestaurantAsync()).Id;
        var dish = await SeedDishAsync(restaurantId);
        dish.Id++;
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurantId}/dishes/{dish.Id}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });

        Assert.Multiple(() =>
        {
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }
    
    [Fact]
    
    public async Task GetDishOfRestaurant_ForDishBelongingToDifferentRestaurant_ReturnsNotFound()
    {
        //Arrange
        var restaurantId = (await SeedRestaurantAsync()).Id;
        var dish = await SeedDishAsync(restaurantId);
        restaurantId++;
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurantId}/dishes/{dish.Id}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });

        Assert.Multiple(() =>
        {
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }
    
    

    [Fact]
    
    public async Task GetDishOfRestaurant_ForExistingDish_ReturnsOk()
    {
        //Arrange
        var restaurantId = (await SeedRestaurantAsync()).Id;
        var dish = await SeedDishAsync(restaurantId);
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurantId}/dishes/{dish.Id}");
        var dishDto = await response.Content.ReadFromJsonAsync<DishDto>();

        //Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.NotNull(dishDto);

        Assert.Multiple(() =>
        {
            Assert.Equal(dish.Id, dishDto.Id);
            Assert.Equal(dish.Name, dishDto.Name);
            Assert.Equal(dish.Description, dishDto.Description);
            Assert.Equal(dish.Price, dishDto.Price);
            Assert.Null(dishDto.KiloCalories);
        });
    }

    [Fact]

    public async Task CreateDishForRestaurant_ForNotAuthenticatedUser_ReturnsUnauthorized()
    {
        //Arrange
        var request = new CreateDishRequestBuilder().Build();
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/dishes", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]

    public async Task CreateDishForRestaurant_ForRegularUsers_ReturnsForbidden()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.User);
        
        var request = new CreateDishRequestBuilder().Build();
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/dishes", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    
    [Fact]

    public async Task CreateDishForRestaurant_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        var request = new CreateDishRequestBuilder()
            .WithName(string.Empty)
            .WithPrice(-1)
            .Build();
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["Price"] = new[] {"Price must be non-negative." },
            ["Name"] = new[] {"'Name' must not be empty." },
        };
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/dishes", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.Deserialize<Dictionary<string, string[]>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }

    [Fact]

    public async Task CreateDishForRestaurant_ForNonExistingRestaurant_ReturnsNotFound()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        var request = new CreateDishRequestBuilder().Build();
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/dishes", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });        
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }

    [Fact]

    public async Task CreateDishForRestaurant_ForUserWhoIsNotTheOwnerOfRestaurant_ReturnsForbidden()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var request = new CreateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId + 1, Roles.Owner);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }

    [Fact] 
    
    public async Task CreateDishForRestaurant_ForOwnerNotAtLegalAge_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().WithDateOfBirth(TestConstants.InvalidDateOfBirth).Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        var request = new CreateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }

    [Fact]

    public async Task CreateDishForRestaurant_ForValidInput_ReturnsCreated()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var request = new CreateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes", request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var locationUri = response.Headers.Location;
        Assert.NotNull(locationUri);
        
        int dishId = int.Parse(locationUri.Segments[^1]);
        Assert.StartsWith($"/{RequestUri}/{restaurant.Id}/dishes/{dishId}", locationUri.AbsolutePath);
        
        await ExecuteDbContextAsync(async db =>
        {
            var dto = await db.Dishes.FindAsync(dishId);
            
            Assert.Multiple(() =>
            {
                Assert.NotNull(dto);
                Assert.Equal(request.Name, dto.Name);
                Assert.Equal(request.Description, dto.Description);
                Assert.Equal(request.Price, dto.Price);
                Assert.Equal(restaurant.Id, dto.RestaurantId);
                Assert.Null(dto.KiloCalories);
            });
        });
    }

    [Fact]

    public async Task UpdateDishFor_ForNonExistingDishInTheRestaurant_ReturnsNotFound()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var dish = await SeedDishAsync(restaurant.Id);
        restaurant.Id++;
        var request = new UpdateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.PutAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes/{dish.Id}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }

    [Fact]

    public async Task UpdateDishFor_ForUserWhoIsNotTheOwnerOfRestaurant_ReturnsForbidden()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var dish = await SeedDishAsync(restaurant.Id);
        var request = new UpdateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId + 1, Roles.Owner);
        
        //Act
        var response = await Client.PutAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes/{dish.Id}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }
    
    [Fact]

    public async Task UpdateDishFor_ForOwnerNotAtLegalAge_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().WithDateOfBirth(TestConstants.InvalidDateOfBirth).Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        var dish = await SeedDishAsync(restaurant.Id);
        
        var request = new UpdateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.PutAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes/{dish.Id}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }

    [Fact]

    public async Task UpdateDishFor_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var dish = await SeedDishAsync(restaurant.Id);
        var request = new UpdateDishRequestBuilder().Build();
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.PutAsJsonAsync($"{RequestUri}/{restaurant.Id}/dishes/{dish.Id}", request);
        
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        await ExecuteDbContextAsync(async db =>
        {
            var updatedDish = await db.Dishes.FindAsync(dish.Id);
            
            Assert.Multiple(() =>
            {
                Assert.NotNull(updatedDish);
                Assert.Equal(request.Name, updatedDish.Name);
                Assert.Equal(request.Description, updatedDish.Description);
                Assert.Equal(request.Price, updatedDish.Price);
                Assert.Null(updatedDish.KiloCalories);
            });
        });
    }

    [Fact]

    public async Task DeleteAllDishes_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        await SeedDishesAsync(restaurant.Id);
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{restaurant.Id}/dishes/");
        
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await ExecuteDbContextAsync(async db =>
        {
            bool anyDishes = await db.Dishes.AnyAsync(d => d.RestaurantId == restaurant.Id);
            Assert.False(anyDishes);
        });
    }

    [Fact]

    public async Task DeleteDishOfRestaurant_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var restaurant = await SeedRestaurantAsync();
        var dish = await SeedDishAsync(restaurant.Id);
        
        AuthenticateAsUser(restaurant.OwnerId, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{restaurant.Id}/dishes/{dish.Id}");
        
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        await ExecuteDbContextAsync(async db =>
        {
            bool isFound = await db.Dishes.AnyAsync(d => d.Id == dish.Id);
            
            Assert.False(isFound);
        });
    }
    
    private async Task SeedDishesAsync(int restaurantId)
    {
        var dishes = new List<Dish>
        {
            new DishBuilder()
                .WithName("Gnocchi")
                .WithDescription("Handmade potato gnocchi baked with tomato sauce, fresh mozzarella, and basil.")
                .WithPrice(13.50m)
                .WithKiloCalories(710)
                .WithRestaurantId(restaurantId)
                .Build(),

            new DishBuilder()
                .WithName("Spaghetti Carbonara")
                .WithDescription("Authentic Roman style with crispy guanciale, pecorino romano, and fresh egg yolks.")
                .WithPrice(14.00m)
                .WithKiloCalories(720)
                .WithRestaurantId(restaurantId)
                .Build(),

            new DishBuilder()
                .WithName("Osso Buco")
                .WithDescription("Slow-braised veal shanks with vegetables, white wine, and broth, served with gremolata.")
                .WithPrice(28.00m)
                .WithKiloCalories(950)
                .WithRestaurantId(restaurantId)
                .Build(),

            new DishBuilder()
                .WithName("Lasagna")
                .WithDescription("Layered pasta with slow-cooked beef ragu, creamy béchamel, and parmigiano reggiano.")
                .WithPrice(15.50m)
                .WithKiloCalories(880)
                .WithRestaurantId(restaurantId)
                .Build(),

            new DishBuilder()
                .WithName("Tiramisu")
                .WithDescription("Traditional espresso-soaked ladyfingers with mascarpone cream and cocoa powder.")
                .WithPrice(8.00m)
                .WithKiloCalories(450)
                .WithRestaurantId(restaurantId)
                .Build(),

            new DishBuilder()
                .WithName("Saltimbocca")
                .WithDescription("Tender veal slices wrapped with prosciutto and sage, marinated in white wine.")
                .WithPrice(22.50m)
                .WithKiloCalories(580)
                .WithRestaurantId(restaurantId)
                .Build()
        };

        await ExecuteDbContextAsync(async db =>
        {
            db.Dishes.AddRange(dishes);
            await db.SaveChangesAsync();
        });
    }

    private async Task<Restaurant> SeedRestaurantAsync()
    {
        var category = new CategoryBuilder().WithName("Italian")
                                            .Build();
        
        var user = new UserBuilder().Build();

        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        return restaurant;
    }

    private async Task<Dish> SeedDishAsync(int restaurantId)
    {
        var dish = new DishBuilder()
            .WithRestaurantId(restaurantId)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Dishes.Add(dish);
            await db.SaveChangesAsync();
        });
        
        return dish;
    }
    
    private static IReadOnlyList<string> GetDishNames(IReadOnlyList<DishDto> dishes)
    {
        return dishes.Select(x => x.Name)
                     .ToList();
    }
}